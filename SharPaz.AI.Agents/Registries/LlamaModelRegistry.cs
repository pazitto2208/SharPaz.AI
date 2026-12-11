using SharPaz.AI.Agents.Extensions;
using SharPaz.AI.Agents.Models.Llama;
using LLama;
using LLama.Common;
using LLama.Native;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SharPaz.AI.Agents.Registries;

public sealed class LlamaModelRegistry : IDisposable
{
    private const string AIDirectoryName = ".ai";
    private const string ModelsDirectoryName = "models";
    private static readonly Regex s_shardFileNameRegex = new(
        @"^(?<prefix>.+)-(?<index>\d{5})-of-(?<count>\d{5})\.gguf$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private readonly Dictionary<string, LlamaModel> _models = new(StringComparer.Ordinal);
    private readonly object _syncRoot = new();
    private bool _disposed;

    public LlamaModelRegistry()
    {
        NativeLibraryConfig.LLama.WithLogCallback(static (_, _) => { });
        NativeLibraryConfig.Mtmd.WithLogCallback(static (_, _) => { });
        NativeLibraryConfig.All.WithLogCallback(static (_, _) => { });
        NativeLogConfig.llama_log_set(static (_, _) => { });
    }

    public LlamaModel GetModel(string modelName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);

        lock (_syncRoot)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            var modelDirectory = GetModelPath(modelName);
            if (_models.TryGetValue(modelDirectory, out var model))
            {
                return model;
            }

            model = LoadModel(modelDirectory);
            _models.Add(modelDirectory, model);
            return model;
        }
    }

    public void Dispose()
    {
        lock (_syncRoot)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            List<Exception>? disposalExceptions = null;

            foreach (var model in _models.Values)
            {
                try
                {
                    model.Dispose();
                }
                catch (Exception exception)
                {
                    (disposalExceptions ??= []).Add(exception);
                }
            }

            _models.Clear();

            if (disposalExceptions is not null)
            {
                throw new AggregateException("One or more Llama models could not be disposed.", disposalExceptions);
            }
        }
    }

    private static LlamaModel LoadModel(string modelDirectory)
    {
        var (languageModelFiles, visionEncoderPath) = GetModelFilepaths(modelDirectory);
        var languageModelPath = languageModelFiles[0];
        var modelParams = new ModelParams(languageModelPath).WithDynamicGpuLayerCount();
        var languageModelWeights = LLamaWeights.LoadFromFile(modelParams);
        MtmdWeights? visionWeights = null;

        try
        {
            string? mediaMarker = null;
            if (visionEncoderPath is not null)
            {
                var mtmdParams = MtmdContextParams.Default();
                mediaMarker = mtmdParams.MediaMarker ?? NativeApi.MtmdDefaultMarker() ?? "<media>";
                visionWeights = MtmdWeights.LoadFromFile(visionEncoderPath, languageModelWeights, mtmdParams);
            }

            var profile = LlamaModelProfileModel.Create(
                Path.GetFileName(modelDirectory),
                languageModelFiles,
                visionEncoderPath,
                languageModelWeights);

            return new LlamaModel(profile, languageModelWeights, visionWeights, mediaMarker);
        }
        catch
        {
            visionWeights?.Dispose();
            languageModelWeights.Dispose();
            throw;
        }
    }

    private static string GetSolutionPath()
    {
        string[] basePaths = [Directory.GetCurrentDirectory(), AppContext.BaseDirectory];

        foreach (var basePath in basePaths)
        {
            for (var directory = new DirectoryInfo(basePath); directory is not null; directory = directory.Parent)
            {
                if (File.Exists(Path.Combine(directory.FullName, "SharPaz.AI.slnx")))
                {
                    return directory.FullName;
                }
            }
        }

        throw new DirectoryNotFoundException("Could not find the SharPaz.AI.slnx solution root.");
    }

    private static string GetModelPath(string modelName)
    {
        if (modelName is "." or ".." || modelName.Contains('/') || modelName.Contains('\\'))
        {
            throw new ArgumentException("The model name must be a single directory name.", nameof(modelName));
        }

        var modelsPath = Path.Combine(GetSolutionPath(), AIDirectoryName, ModelsDirectoryName);
        if (!Directory.Exists(modelsPath))
        {
            throw new DirectoryNotFoundException($"The AI models directory was not found: '{modelsPath}'.");
        }

        var modelDirectory = Path.GetFullPath(Path.Combine(modelsPath, modelName));
        if (!Directory.Exists(modelDirectory))
        {
            throw new DirectoryNotFoundException($"The model directory was not found: '{modelDirectory}'.");
        }

        return modelDirectory;
    }

    private static (string[] LanguageModelFiles, string? VisionEncoderPath) GetModelFilepaths(string modelDirectory)
    {
        var ggufFiles = Directory.EnumerateFiles(modelDirectory)
            .Where(path => string.Equals(Path.GetExtension(path), ".gguf", StringComparison.OrdinalIgnoreCase))
            .ToLookup(IsVisionEncoder);

        var languageModelFiles = ggufFiles[false].ToArray();
        var visionEncoderFiles = ggufFiles[true].ToArray();

        if (languageModelFiles.Length == 0)
        {
            throw new FileNotFoundException($"No language model GGUF file was found in '{modelDirectory}'.");
        }

        if (visionEncoderFiles.Length > 1)
        {
            throw new InvalidOperationException($"Multiple vision encoder GGUF files were found in '{modelDirectory}'. Keep only one vision encoder in each model directory.");
        }

        return (ResolveLanguageModelFiles(modelDirectory, languageModelFiles), visionEncoderFiles.SingleOrDefault());
    }

    private static string[] ResolveLanguageModelFiles(string modelDirectory, string[] paths)
    {
        static ShardFile? ParseShard(string path)
        {
            var match = s_shardFileNameRegex.Match(Path.GetFileName(path));
            if (!match.Success ||
                !int.TryParse(match.Groups["index"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var index) ||
                !int.TryParse(match.Groups["count"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var count))
            {
                return null;
            }

            return new ShardFile(path, match.Groups["prefix"].Value, index, count);
        }

        var shards = paths.Select(ParseShard).ToArray();
        if (paths.Length == 1 && shards[0] is null)
        {
            return paths;
        }

        if (shards.Any(shard => shard is null))
        {
            throw new InvalidOperationException(
                $"Multiple language model GGUF files were found in '{modelDirectory}', but they do not form one complete GGUF shard set.");
        }

        var shardSet = shards.Select(shard => shard!).ToArray();
        var groups = shardSet
            .GroupBy(shard => shard.Prefix, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (groups.Length != 1)
        {
            throw new InvalidOperationException(
                $"Multiple language model GGUF files were found in '{modelDirectory}'. Keep one model or one complete sharded model in each directory.");
        }

        var group = groups[0].OrderBy(shard => shard.Index).ToArray();
        var expectedCount = group[0].Count;
        if (group.Any(shard => shard.Count != expectedCount) ||
            group.Length != expectedCount ||
            group.Where((shard, index) => shard.Index != index + 1).Any())
        {
            throw new InvalidOperationException(
                $"The GGUF shard set in '{modelDirectory}' is incomplete or inconsistent; expected shards 00001 through {expectedCount:D5}.");
        }

        return group.Select(shard => shard.Path).ToArray();
    }

    private static bool IsVisionEncoder(string path)
    {
        var fileName = Path.GetFileName(path);
        return fileName.Contains("mmproj", StringComparison.OrdinalIgnoreCase)
            || fileName.StartsWith("vision", StringComparison.OrdinalIgnoreCase)
            || fileName.StartsWith("encoder", StringComparison.OrdinalIgnoreCase);
    }

    private sealed record ShardFile(string Path, string Prefix, int Index, int Count);
}

public sealed class LlamaModel : IDisposable
{
    public LlamaModelProfileModel Profile { get; }
    public string ModelPath => Profile.ModelPath;
    public LLamaWeights Weights { get; }
    public MtmdWeights? VisionWeights { get; }
    public string? MediaMarker { get; }
    public DateTimeOffset CreatedAt { get; }

    internal LlamaModel(LlamaModelProfileModel profile, LLamaWeights weights, MtmdWeights? visionWeights, string? mediaMarker)
    {
        Profile = profile;
        Weights = weights;
        VisionWeights = visionWeights;
        MediaMarker = mediaMarker;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Dispose()
    {
        try
        {
            VisionWeights?.Dispose();
        }
        finally
        {
            Weights.Dispose();
        }
    }
}
