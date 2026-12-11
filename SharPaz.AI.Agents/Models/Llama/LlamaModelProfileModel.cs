using System.Collections.ObjectModel;
using System.Globalization;
using LLama;
using LLama.Abstractions;
using LLama.Transformers;

namespace SharPaz.AI.Agents.Models.Llama;

public sealed class LlamaModelProfileModel
{
    public string ModelId { get; }
    public IReadOnlyList<string> ModelFiles { get; }
    public string ModelPath => ModelFiles[0];
    public string? VisionEncoderPath { get; }
    public string? Name { get; }
    public string? Architecture { get; }
    public uint? TrainingContextSize { get; }
    public int? EmbeddingLength { get; }
    public ulong ParameterCount { get; }
    public string Quantization { get; }
    public bool SupportsVision => VisionEncoderPath is not null;
    public string? ChatTemplate { get; }
    public bool SupportsChat => !string.IsNullOrWhiteSpace(ChatTemplate);
    public IReadOnlyDictionary<string, string> Metadata { get; }
    public IReadOnlyDictionary<string, string> ChatTemplateMetadata { get; }

    private LlamaModelProfileModel(
        string modelId,
        IReadOnlyList<string> modelFiles,
        string? visionEncoderPath,
        string? name,
        string? architecture,
        uint? trainingContextSize,
        int? embeddingLength,
        ulong parameterCount,
        string quantization,
        string? chatTemplate,
        IReadOnlyDictionary<string, string> metadata,
        IReadOnlyDictionary<string, string> chatTemplateMetadata)
    {
        ModelId = modelId;
        ModelFiles = modelFiles;
        VisionEncoderPath = visionEncoderPath;
        Name = name;
        Architecture = architecture;
        TrainingContextSize = trainingContextSize;
        EmbeddingLength = embeddingLength;
        ParameterCount = parameterCount;
        Quantization = quantization;
        ChatTemplate = chatTemplate;
        Metadata = metadata;
        ChatTemplateMetadata = chatTemplateMetadata;
    }

    internal static LlamaModelProfileModel Create(
        string modelId,
        IEnumerable<string> modelFiles,
        string? visionEncoderPath,
        LLamaWeights weights)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelId);
        ArgumentNullException.ThrowIfNull(modelFiles);
        ArgumentNullException.ThrowIfNull(weights);

        var modelFileList = modelFiles.ToArray();
        if (modelFileList.Length == 0)
        {
            throw new ArgumentException("At least one GGUF model file is required.", nameof(modelFiles));
        }

        var metadata = weights.Metadata.ToDictionary(
            pair => pair.Key,
            pair => pair.Value,
            StringComparer.Ordinal);
        var architecture = GetMetadataValue(metadata, "general.architecture");
        var chatTemplateMetadata = metadata
            .Where(pair => pair.Key.StartsWith("tokenizer.chat_template", StringComparison.Ordinal))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

        return new LlamaModelProfileModel(
            modelId,
            Array.AsReadOnly(modelFileList),
            visionEncoderPath,
            GetMetadataValue(metadata, "general.name"),
            architecture,
            ParseUnsignedMetadata(metadata, architecture, "context_length"),
            ParseIntMetadata(metadata, architecture, "embedding_length"),
            weights.ParameterCount,
            weights.NativeHandle.FileType.ToString(),
            weights.NativeHandle.GetTemplate(strict: false),
            new ReadOnlyDictionary<string, string>(metadata),
            new ReadOnlyDictionary<string, string>(chatTemplateMetadata));
    }

    public IHistoryTransform CreateHistoryTransform(LLamaWeights weights)
    {
        ArgumentNullException.ThrowIfNull(weights);

        if (!SupportsChat)
        {
            var architecture = Architecture ?? "unknown";
            throw new NotSupportedException(
                $"GGUF model '{ModelId}' (architecture '{architecture}') has no chat template supported by this LLamaSharp runtime.");
        }

        return new PromptTemplateTransformer(weights);
    }

    private static string? GetMetadataValue(
        IReadOnlyDictionary<string, string> metadata,
        string key) =>
        metadata.TryGetValue(key, out var value) ? value : null;

    private static uint? ParseUnsignedMetadata(
        IReadOnlyDictionary<string, string> metadata,
        string? architecture,
        string key)
    {
        if (architecture is null ||
            !metadata.TryGetValue($"{architecture}.{key}", out var value) ||
            !uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed))
        {
            return null;
        }

        return parsed;
    }

    private static int? ParseIntMetadata(
        IReadOnlyDictionary<string, string> metadata,
        string? architecture,
        string key)
    {
        if (architecture is null ||
            !metadata.TryGetValue($"{architecture}.{key}", out var value) ||
            !int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed))
        {
            return null;
        }

        return parsed;
    }
}
