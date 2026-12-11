using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using LLama.Common;
using LLama.Native;

namespace SharPaz.AI.Agents.Extensions;

public static class LlamaParamsExtension
{
    // Share of free VRAM reserved for the weights: the rest is needed for the KV cache and compute buffers.
    private const double VramBudgetFactor = 0.75;
    // Share of the available system RAM that the KV cache may occupy.
    private const double RamBudgetFactor = 0.5;
    private const uint MinContextSize = 2048;

    /// <summary>
    /// Sets <see cref="ModelParams.GpuLayerCount"/> based on the available hardware:
    /// full offload on Apple Silicon (unified memory), computed from the free VRAM
    /// on Windows (DXGI, all vendors) and Linux (nvidia-smi / amdgpu sysfs), CPU-only otherwise.
    /// </summary>
    public static ModelParams WithDynamicGpuLayerCount(this ModelParams modelParams)
    {
        ArgumentNullException.ThrowIfNull(modelParams);

        modelParams.GpuLayerCount = ResolveGpuLayerCount(modelParams.ModelPath);
        return modelParams;
    }

    /// <summary>
    /// Sets <see cref="ModelParams.ContextSize"/> based on the available memory:
    /// the requested size (or the model's training context when null) is capped by
    /// what the KV cache can occupy in the free VRAM/RAM of the current machine.
    /// Call after setting <see cref="ModelParams.TypeK"/>/<see cref="ModelParams.TypeV"/>,
    /// so a quantized KV cache allows for a larger context.
    /// </summary>
    public static ModelParams WithDynamicContextSize(this ModelParams modelParams, uint? requestedContextSize = null)
    {
        ArgumentNullException.ThrowIfNull(modelParams);

        modelParams.ContextSize = ResolveContextSize(modelParams, requestedContextSize);
        return modelParams;
    }

    private static uint ResolveContextSize(ModelParams modelParams, uint? requestedContextSize)
    {
        var info = TryReadGgufModelInfo(modelParams.ModelPath);

        var trainContext = info?.ContextLength is > 0
            ? (uint)Math.Min(info.ContextLength.Value, uint.MaxValue)
            : MinContextSize;
        var desiredContext = Math.Min(requestedContextSize ?? trainContext, trainContext);

        var kvBytesPerToken = ComputeKvBytesPerToken(info, modelParams);
        if (kvBytesPerToken is not > 0)
        {
            // Unknown KV geometry: trust the request but never exceed the training context.
            return desiredContext;
        }

        var budgetTokens = GetKvMemoryBudgetBytes() / kvBytesPerToken.Value;
        var contextFloor = Math.Min(MinContextSize, trainContext);
        var maxContext = (uint)Math.Clamp(budgetTokens, contextFloor, trainContext);

        return Math.Min(desiredContext, maxContext);
    }

    private static long? ComputeKvBytesPerToken(GgufModelInfo? info, ModelParams modelParams)
    {
        if (info?.BlockCount is not > 0)
        {
            return null;
        }

        var kvHeads = info.HeadCountKv ?? info.HeadCount;
        var headDim = info.EmbeddingLength is > 0 && info.HeadCount is > 0
            ? info.EmbeddingLength / info.HeadCount
            : null;
        var keyDim = info.KeyLength ?? headDim;
        var valueDim = info.ValueLength ?? headDim;

        if (kvHeads is not > 0 || keyDim is not > 0 || valueDim is not > 0)
        {
            return null;
        }

        var keyBytes = keyDim.Value * GetKvBytesPerElement(modelParams.TypeK);
        var valueBytes = valueDim.Value * GetKvBytesPerElement(modelParams.TypeV);
        return (long)(info.BlockCount.Value * kvHeads.Value * (keyBytes + valueBytes));
    }

    private static double GetKvBytesPerElement(GGMLType? type) => type switch
    {
        null or GGMLType.GGML_TYPE_F16 => 2,
        GGMLType.GGML_TYPE_F32 => 4,
        _ => 1, // quantized KV cache
    };

    private static long GetKvMemoryBudgetBytes()
    {
        var ramBudgetBytes = (long)(GetAvailableSystemMemoryBytes() * RamBudgetFactor);

        // Apple Silicon: unified memory, the system RAM is the only pool.
        if (OperatingSystem.IsMacOS())
        {
            return ramBudgetBytes;
        }

        var freeVramBytes = TryGetFreeVramBytes();
        if (freeVramBytes is null)
        {
            return ramBudgetBytes;
        }

        // The KV cache placement follows the layer offload, which is unknown here:
        // take the most constrained pool to stay safe on both full and partial offload.
        var vramBudgetBytes = (long)(freeVramBytes.Value * VramBudgetFactor);
        return Math.Min(vramBudgetBytes, ramBudgetBytes);
    }

    private static long GetAvailableSystemMemoryBytes()
    {
        long? availableBytes = null;
        if (OperatingSystem.IsWindows())
        {
            availableBytes = TryGetWindowsAvailableMemoryBytes();
        }
        else if (OperatingSystem.IsLinux())
        {
            availableBytes = TryGetLinuxAvailableMemoryBytes();
        }
        else if (OperatingSystem.IsMacOS())
        {
            availableBytes = TryGetMacAvailableMemoryBytes();
        }

        // Fallback: half of the physical memory visible to the process.
        return availableBytes ?? GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 2;
    }

    [SupportedOSPlatform("windows")]
    private static long? TryGetWindowsAvailableMemoryBytes()
    {
        try
        {
            var status = new MemoryStatusEx { dwLength = (uint)Marshal.SizeOf<MemoryStatusEx>() };
            return GlobalMemoryStatusEx(ref status) ? checked((long)status.ullAvailPhys) : null;
        }
        catch
        {
            return null;
        }
    }

    [SupportedOSPlatform("linux")]
    private static long? TryGetLinuxAvailableMemoryBytes()
    {
        try
        {
            foreach (var line in File.ReadLines("/proc/meminfo"))
            {
                if (!line.StartsWith("MemAvailable:", StringComparison.Ordinal))
                {
                    continue;
                }

                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return parts.Length >= 2 && long.TryParse(parts[1], out var kibibytes)
                    ? kibibytes * 1024L
                    : null;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    [SupportedOSPlatform("macos")]
    private static long? TryGetMacAvailableMemoryBytes()
    {
        var output = TryGetProcessOutput("vm_stat", string.Empty);
        if (output is null)
        {
            return null;
        }

        var pageSizeMatch = Regex.Match(output, @"page size of (\d+) bytes");
        if (!pageSizeMatch.Success || !long.TryParse(pageSizeMatch.Groups[1].Value, out var pageSize))
        {
            return null;
        }

        static long? GetPages(string output, string label)
        {
            var match = Regex.Match(output, $@"Pages {label}:\s+(\d+)");
            return match.Success && long.TryParse(match.Groups[1].Value, out var pages) ? pages : null;
        }

        var freePages = GetPages(output, "free");
        if (freePages is null)
        {
            return null;
        }

        // Inactive pages are reclaimable, so they count as available.
        var inactivePages = GetPages(output, "inactive") ?? 0;
        return (freePages.Value + inactivePages) * pageSize;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx lpBuffer);

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    private static int ResolveGpuLayerCount(string languageModelPath)
    {
        // Apple Silicon / Metal: unified memory, full offload is always safe.
        if (OperatingSystem.IsMacOS())
        {
            return -1;
        }

        var freeVramBytes = TryGetFreeVramBytes();
        if (freeVramBytes is null)
        {
            return 0;
        }

        var weightsBytes = new FileInfo(languageModelPath).Length;
        var vramBudgetBytes = (long)(freeVramBytes.Value * VramBudgetFactor);

        if (vramBudgetBytes >= weightsBytes)
        {
            return -1;
        }

        var blockCount = TryReadGgufModelInfo(languageModelPath)?.BlockCount;
        if (blockCount is not > 0)
        {
            return 0;
        }

        // +1 to account for embedding/output in addition to the transformer blocks.
        var bytesPerLayer = weightsBytes / (double)(blockCount.Value + 1);
        return Math.Clamp((int)(vramBudgetBytes / bytesPerLayer), 0, (int)blockCount.Value);
    }

    private static long? TryGetFreeVramBytes()
    {
        if (OperatingSystem.IsWindows())
        {
            // DXGI covers all vendors (NVIDIA, AMD, Intel) with the real memory budget.
            return TryGetDxgiFreeVramBytes() ?? TryGetNvidiaFreeVramBytes();
        }

        if (OperatingSystem.IsLinux())
        {
            var nvidiaFree = TryGetNvidiaFreeVramBytes();
            var amdFree = TryGetAmdFreeVramBytes();

            if (nvidiaFree is null)
            {
                return amdFree;
            }

            return amdFree is null ? nvidiaFree : Math.Max(nvidiaFree.Value, amdFree.Value);
        }

        return null;
    }

    [SupportedOSPlatform("windows")]
    private static long? TryGetDxgiFreeVramBytes()
    {
        try
        {
            return DxgiInterop.GetMaxFreeVideoMemoryBytes();
        }
        catch
        {
            return null;
        }
    }

    [SupportedOSPlatform("linux")]
    private static long? TryGetAmdFreeVramBytes()
    {
        // The amdgpu driver exposes the VRAM through sysfs; covers both dedicated and integrated AMD GPUs.
        const string drmPath = "/sys/class/drm";

        try
        {
            if (!Directory.Exists(drmPath))
            {
                return null;
            }

            long maxFreeBytes = 0;
            foreach (var devicePath in Directory.EnumerateDirectories(drmPath))
            {
                var totalPath = Path.Combine(devicePath, "device", "mem_info_vram_total");
                var usedPath = Path.Combine(devicePath, "device", "mem_info_vram_used");

                if (!File.Exists(totalPath) || !File.Exists(usedPath))
                {
                    continue;
                }

                if (!long.TryParse(File.ReadAllText(totalPath).Trim(), out var totalBytes)
                    || !long.TryParse(File.ReadAllText(usedPath).Trim(), out var usedBytes))
                {
                    continue;
                }

                var freeBytes = totalBytes - usedBytes;
                if (freeBytes > maxFreeBytes)
                {
                    maxFreeBytes = freeBytes;
                }
            }

            return maxFreeBytes > 0 ? maxFreeBytes : null;
        }
        catch
        {
            return null;
        }
    }

    private static long? TryGetNvidiaFreeVramBytes()
    {
        foreach (var executable in GetNvidiaSmiCandidates())
        {
            var freeVramBytes = TryQueryNvidiaFreeVramBytes(executable);
            if (freeVramBytes is not null)
            {
                return freeVramBytes;
            }
        }

        return null;
    }

    private static IEnumerable<string> GetNvidiaSmiCandidates()
    {
        // Linux and recent Windows drivers: on the PATH. Older Windows drivers: NVSMI folder.
        yield return "nvidia-smi";

        if (OperatingSystem.IsWindows())
        {
            var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            if (!string.IsNullOrEmpty(programFiles))
            {
                yield return Path.Combine(programFiles, "NVIDIA Corporation", "NVSMI", "nvidia-smi.exe");
            }
        }
    }

    private static long? TryQueryNvidiaFreeVramBytes(string executable)
    {
        var output = TryGetProcessOutput(executable, "--query-gpu=memory.free --format=csv,noheader,nounits");
        if (output is null)
        {
            // nvidia-smi missing or not runnable: no usable NVIDIA GPU.
            return null;
        }

        long maxFreeMiB = 0;
        foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (long.TryParse(line, out var freeMiB) && freeMiB > maxFreeMiB)
            {
                maxFreeMiB = freeMiB;
            }
        }

        return maxFreeMiB > 0 ? maxFreeMiB * 1024L * 1024L : null;
    }

    private static string? TryGetProcessOutput(string fileName, string arguments)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using var process = Process.Start(startInfo);
            if (process is null)
            {
                return null;
            }

            var output = process.StandardOutput.ReadToEnd();
            return process.WaitForExit(5_000) && process.ExitCode == 0 ? output : null;
        }
        catch
        {
            return null;
        }
    }

    private static GgufModelInfo? TryReadGgufModelInfo(string modelPath)
    {
        try
        {
            using var stream = File.OpenRead(modelPath);
            using var reader = new BinaryReader(stream);

            if (reader.ReadUInt32() != 0x46554747u) // "GGUF" little-endian
            {
                return null;
            }

            var version = reader.ReadUInt32();
            if (version is < 2 or > 3)
            {
                return null;
            }

            reader.ReadUInt64(); // tensor count
            var kvCount = reader.ReadUInt64();

            var info = new GgufModelInfo();
            for (ulong i = 0; i < kvCount; i++)
            {
                var key = ReadGgufString(reader);
                var valueType = reader.ReadUInt32();

                if (key.EndsWith(".block_count", StringComparison.Ordinal))
                {
                    info.BlockCount = ReadGgufNumber(reader, valueType);
                }
                else if (key.EndsWith(".context_length", StringComparison.Ordinal))
                {
                    info.ContextLength = ReadGgufNumber(reader, valueType);
                }
                else if (key.EndsWith(".embedding_length", StringComparison.Ordinal))
                {
                    info.EmbeddingLength = ReadGgufNumber(reader, valueType);
                }
                else if (key.EndsWith(".attention.head_count", StringComparison.Ordinal))
                {
                    info.HeadCount = ReadGgufNumber(reader, valueType);
                }
                else if (key.EndsWith(".attention.head_count_kv", StringComparison.Ordinal))
                {
                    info.HeadCountKv = ReadGgufNumber(reader, valueType);
                }
                else if (key.EndsWith(".attention.key_length", StringComparison.Ordinal))
                {
                    info.KeyLength = ReadGgufNumber(reader, valueType);
                }
                else if (key.EndsWith(".attention.value_length", StringComparison.Ordinal))
                {
                    info.ValueLength = ReadGgufNumber(reader, valueType);
                }
                else
                {
                    SkipGgufValue(reader, valueType);
                }
            }

            return info;
        }
        catch
        {
            return null;
        }
    }

    private static long? ReadGgufNumber(BinaryReader reader, uint valueType)
    {
        switch (valueType)
        {
            case 0: return reader.ReadByte();
            case 1: return reader.ReadSByte();
            case 2: return reader.ReadUInt16();
            case 3: return reader.ReadInt16();
            case 4: return reader.ReadUInt32();
            case 5: return reader.ReadInt32();
            case 6: return (long)reader.ReadSingle();
            case 10: return checked((long)reader.ReadUInt64());
            case 11: return reader.ReadInt64();
            case 12: return (long)reader.ReadDouble();
            default:
                // Non-numeric value (e.g. per-layer arrays): consume it and ignore.
                SkipGgufValue(reader, valueType);
                return null;
        }
    }

    private sealed class GgufModelInfo
    {
        public long? BlockCount { get; set; }
        public long? ContextLength { get; set; }
        public long? EmbeddingLength { get; set; }
        public long? HeadCount { get; set; }
        public long? HeadCountKv { get; set; }
        public long? KeyLength { get; set; }
        public long? ValueLength { get; set; }
    }

    private static string ReadGgufString(BinaryReader reader)
    {
        var length = checked((int)reader.ReadUInt64());
        return Encoding.UTF8.GetString(reader.ReadBytes(length));
    }

    private static void SkipGgufValue(BinaryReader reader, uint valueType)
    {
        switch (valueType)
        {
            case 0 or 1 or 7: // uint8, int8, bool
                reader.BaseStream.Seek(1, SeekOrigin.Current);
                break;
            case 2 or 3: // uint16, int16
                reader.BaseStream.Seek(2, SeekOrigin.Current);
                break;
            case 4 or 5 or 6: // uint32, int32, float32
                reader.BaseStream.Seek(4, SeekOrigin.Current);
                break;
            case 10 or 11 or 12: // uint64, int64, float64
                reader.BaseStream.Seek(8, SeekOrigin.Current);
                break;
            case 8: // string
                reader.BaseStream.Seek(checked((long)reader.ReadUInt64()), SeekOrigin.Current);
                break;
            case 9: // array
                var elementType = reader.ReadUInt32();
                var count = reader.ReadUInt64();
                for (ulong i = 0; i < count; i++)
                {
                    SkipGgufValue(reader, elementType);
                }
                break;
            default:
                throw new InvalidDataException($"Unknown GGUF value type: {valueType}.");
        }
    }

    /// <summary>
    /// Minimal DXGI interop to read the real video memory budget (QueryVideoMemoryInfo),
    /// vendor-independent (NVIDIA, AMD, Intel). Windows only.
    /// </summary>
    [SupportedOSPlatform("windows")]
    private static class DxgiInterop
    {
        private const uint AdapterFlagSoftware = 2; // DXGI_ADAPTER_FLAG_SOFTWARE
        private const int MemorySegmentGroupLocal = 0; // DXGI_MEMORY_SEGMENT_GROUP_LOCAL

        public static long? GetMaxFreeVideoMemoryBytes()
        {
            var factoryIid = typeof(IDXGIFactory1).GUID;
            if (CreateDXGIFactory1(ref factoryIid, out var factoryObject) < 0)
            {
                return null;
            }

            var factory = (IDXGIFactory1)factoryObject;
            try
            {
                long maxFreeBytes = 0;
                for (uint index = 0; factory.EnumAdapters1(index, out var adapterObject) >= 0; index++)
                {
                    try
                    {
                        if (adapterObject is not IDXGIAdapter3 adapter)
                        {
                            continue;
                        }

                        if (adapter.GetDesc1(out var description) < 0
                            || (description.Flags & AdapterFlagSoftware) != 0)
                        {
                            continue;
                        }

                        if (adapter.QueryVideoMemoryInfo(0, MemorySegmentGroupLocal, out var memoryInfo) < 0)
                        {
                            continue;
                        }

                        var freeBytes = (long)memoryInfo.Budget - (long)memoryInfo.CurrentUsage;
                        if (freeBytes > maxFreeBytes)
                        {
                            maxFreeBytes = freeBytes;
                        }
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(adapterObject);
                    }
                }

                return maxFreeBytes > 0 ? maxFreeBytes : null;
            }
            finally
            {
                Marshal.ReleaseComObject(factory);
            }
        }

        [DllImport("dxgi.dll")]
        private static extern int CreateDXGIFactory1(ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object factory);

        [ComImport]
        [Guid("770aae78-f26f-4dba-a829-253c83d1b387")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDXGIFactory1
        {
            // IDXGIObject
            void Slot01();
            void Slot02();
            void Slot03();
            void Slot04();
            // IDXGIFactory
            void Slot05();
            void Slot06();
            void Slot07();
            void Slot08();
            void Slot09();
            // IDXGIFactory1
            [PreserveSig]
            int EnumAdapters1(uint index, [MarshalAs(UnmanagedType.IUnknown)] out object adapter);
        }

        [ComImport]
        [Guid("645967a4-1392-4310-a798-8053ce3e93fd")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDXGIAdapter3
        {
            // IDXGIObject
            void Slot01();
            void Slot02();
            void Slot03();
            void Slot04();
            // IDXGIAdapter
            void Slot05();
            void Slot06();
            void Slot07();
            // IDXGIAdapter1
            [PreserveSig]
            int GetDesc1(out DxgiAdapterDesc1 description);
            // IDXGIAdapter2
            void Slot09();
            // IDXGIAdapter3
            void Slot10();
            void Slot11();
            [PreserveSig]
            int QueryVideoMemoryInfo(uint nodeIndex, int memorySegmentGroup, out DxgiQueryVideoMemoryInfo memoryInfo);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DxgiAdapterDesc1
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string Description;
            public uint VendorId;
            public uint DeviceId;
            public uint SubSysId;
            public uint Revision;
            public nuint DedicatedVideoMemory;
            public nuint DedicatedSystemMemory;
            public nuint SharedSystemMemory;
            public long AdapterLuid;
            public uint Flags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DxgiQueryVideoMemoryInfo
        {
            public ulong Budget;
            public ulong CurrentUsage;
            public ulong AvailableForReservation;
            public ulong CurrentReservation;
        }
    }
}
