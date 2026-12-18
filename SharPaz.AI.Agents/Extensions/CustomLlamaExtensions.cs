using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using LLama;
using LLama.Abstractions;
using Microsoft.Extensions.AI;

namespace SharPaz.AI.Agents.Extensions
{
    public static class CustomLlamaExtensions
    {
        public static IChatClient AsCustomChatClient(
            this ILLamaExecutor executor,
            string? mediaMarker = null)
        {
            ArgumentNullException.ThrowIfNull(executor);

            return new LlamaChatClient(executor, mediaMarker);
        }

        public static IEmbeddingGenerator<string, Embedding<float>> AsCustomEmbeddingGenerator(
            this LLamaEmbedder embedder,
            string modelId,
            int? embeddingDimensions = default)
        {
            ArgumentNullException.ThrowIfNull(embedder);
            ArgumentException.ThrowIfNullOrWhiteSpace(modelId);

            return new LlamaEmbeddingGenerator(embedder, modelId, embeddingDimensions);
        }
    }

    internal sealed class LlamaEmbeddingGenerator : IEmbeddingGenerator<string, Embedding<float>>, IDisposable
    {
        private readonly LLamaEmbedder _embedder;
        private readonly EmbeddingGeneratorMetadata _metadata;
        private readonly SemaphoreSlim _inferenceLock = new(1, 1);

        public LlamaEmbeddingGenerator(LLamaEmbedder embedder, string modelId, int? embeddingDimensions)
        {
            _embedder = embedder;
            _metadata = new EmbeddingGeneratorMetadata(
                nameof(LLamaEmbedder),
                defaultModelId: modelId,
                defaultModelDimensions: embeddingDimensions ?? embedder.EmbeddingSize);
        }

        public object? GetService(Type serviceType, object? serviceKey = null)
        {
            ArgumentNullException.ThrowIfNull(serviceType);

            if (serviceKey is not null)
            {
                return null;
            }

            if (serviceType == typeof(EmbeddingGeneratorMetadata))
            {
                return _metadata;
            }

            if (serviceType == typeof(LLamaEmbedder))
            {
                return _embedder;
            }

            return serviceType.IsInstanceOfType(this) ? this : null;
        }

        public async Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
            IEnumerable<string> values,
            EmbeddingGenerationOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(values);

            await _inferenceLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                GeneratedEmbeddings<Embedding<float>> results = [];
                foreach (var value in values)
                {
                    var embeddings = await _embedder
                        .GetEmbeddings(value, cancellationToken)
                        .ConfigureAwait(false);

                    if (embeddings.Count != 1)
                    {
                        throw new InvalidOperationException(
                            $"Expected one embedding per input, but LLamaSharp returned {embeddings.Count}.");
                    }

                    results.Add(new Embedding<float>(embeddings[0]));
                }

                return results;
            }
            finally
            {
                _inferenceLock.Release();
            }
        }

        public void Dispose()
        {
            _embedder.Dispose();
            _inferenceLock.Dispose();
        }
    }

    internal sealed class LlamaChatClient : DelegatingChatClient
    {
        private const string ToolCallOpenTag = "<tool_call>";
        private const string ToolCallCloseTag = "</tool_call>";        private const int PdfPageWidth = 320;
        private const int PdfPageHeight = 427;

        private static readonly JsonSerializerOptions s_promptJsonOptions = new(AIJsonUtilities.DefaultOptions)
        {
            WriteIndented = false,
        };

        private static readonly JsonSerializerOptions s_parseJsonOptions = new(AIJsonUtilities.DefaultOptions)
        {
            AllowOutOfOrderMetadataProperties = true,
        };

        private readonly ILLamaExecutor _executor;
        private readonly string _mediaMarker;
        private readonly List<LLama.Native.SafeMtmdEmbed> _pendingEmbeds = [];
        private readonly SemaphoreSlim _inferenceLock = new(1, 1);

        public LlamaChatClient(ILLamaExecutor executor, string? mediaMarker)
            : base(executor.AsChatClient())
        {
            _executor = executor;
            _mediaMarker = mediaMarker ?? LLama.Native.NativeApi.MtmdDefaultMarker() ?? "<media>";
        }

        public override async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(messages);

            var functions = GetAvailableFunctions(options);
            ChatResponse response;

            await _inferenceLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var preparedMessages = PrepareRequestMessages(messages, options, functions);
                response = await base
                    .GetResponseAsync(preparedMessages, options, cancellationToken)
                    .ConfigureAwait(false);
            }
            finally
            {
                ReleaseInference();
            }

            var (contents, parsedContent) = ParseResponseContent(response.Text, functions, options);

            if (!parsedContent)
            {
                return response;
            }

            var lastMessage = response.Messages.LastOrDefault();

            response.Messages =
            [
                new ChatMessage(ChatRole.Assistant, contents)
                {
                    MessageId = lastMessage?.MessageId,
                    CreatedAt = lastMessage?.CreatedAt,
                    AuthorName = lastMessage?.AuthorName,
                },
            ];

            if (contents.Any(content => content is FunctionCallContent))
            {
                response.FinishReason = ChatFinishReason.Stop;
            }

            return response;
        }

        public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(messages);

            var functions = GetAvailableFunctions(options);

            await _inferenceLock.WaitAsync(cancellationToken).ConfigureAwait(false);

            try
            {
                var preparedMessages = PrepareRequestMessages(messages, options, functions);
                var parser = new StreamingTagParser(CreateResponseTagDefinitions(functions));
                List<AIContent> passthrough = [];
                ChatResponseUpdate? lastUpdate = null;
                ChatFinishReason? finishReason = null;
                string sharedMessageId = Guid.NewGuid().ToString("N");

                var streamingResponse = base
                    .GetStreamingResponseAsync(preparedMessages, options, cancellationToken)
                    .ConfigureAwait(false);

                await foreach (var update in streamingResponse)
                {
                    lastUpdate = update;

                    if (update.FinishReason is not null)
                    {
                        finishReason = update.FinishReason;
                    }

                    passthrough.AddRange(update.Contents.Where(content => content is not TextContent));
                    foreach (var content in parser.Append(update.Text))
                    {
                        var parsedUpdate = CreateUpdate(
                            sharedMessageId,
                            content,
                            passthrough,
                            update,
                            content is FunctionCallContent ? ChatFinishReason.Stop : null);

                        if (parsedUpdate is not null)
                        {
                            yield return parsedUpdate;
                            if (content is FunctionCallContent)
                            {
                                passthrough.Clear();
                            }
                        }
                    }
                }

                foreach (var content in parser.Append(string.Empty, isFinal: true))
                {
                    var parsedUpdate = CreateUpdate(
                        sharedMessageId,
                        content,
                        passthrough,
                        lastUpdate,
                        content is FunctionCallContent ? ChatFinishReason.Stop : null);
                    if (parsedUpdate is not null)
                    {
                        yield return parsedUpdate;
                        if (content is FunctionCallContent)
                        {
                            passthrough.Clear();
                        }
                    }
                }

                if (passthrough.Count > 0 || finishReason is not null)
                {
                    foreach (var content in passthrough)
                    {
                        yield return CreateUpdate(
                            sharedMessageId,
                            content,
                            passthrough,
                            lastUpdate);
                    }
                }
            }
            finally
            {
                ReleaseInference();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _inferenceLock.Dispose();
            }

            base.Dispose(disposing);
        }

        private List<ChatMessage> PrepareRequestMessages(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options,
            IReadOnlyList<AIFunctionDeclaration> functions)
        {
            var chatMessages = messages.ToList();
            var firstPromptMessageIndex = GetFirstPromptMessageIndex(chatMessages);

            var preparedMessages = chatMessages
                .Select((message, index) => PrepareMessage(message, index >= firstPromptMessageIndex))
                .ToList();

            var systemPrompt = CreateSystemPrompt(functions, options);

            if (systemPrompt.Length > 0)
            {
                preparedMessages.Insert(0, new ChatMessage(ChatRole.System, systemPrompt));
            }

            return preparedMessages;
        }

        private ChatMessage PrepareMessage(ChatMessage message, bool loadMedia)
        {
            if (!message.Contents.Any(content =>
                content is FunctionCallContent
                    or FunctionResultContent
                    or TextReasoningContent
                || (loadMedia && content is DataContent)))
            {
                return message;
            }

            List<AIContent> contents = [];

            foreach (var content in message.Contents)
            {
                switch (content)
                {
                    case FunctionCallContent functionCall:
                        var fcJson = JsonSerializer.Serialize(new JsonObject
                        {
                            ["$type"] = "functionCall",
                            ["name"] = functionCall.Name,
                            ["arguments"] = JsonSerializer.SerializeToNode(functionCall.Arguments ?? new Dictionary<string, object?>(), s_promptJsonOptions),
                        });
                        contents.Add(new TextContent($"{ToolCallOpenTag}{fcJson}{ToolCallCloseTag}"));
                        break;

                    case FunctionResultContent functionResult:
                        var frJson = JsonSerializer.Serialize(new JsonObject
                        {
                            ["$type"] = "functionResult",
                            ["callId"] = functionResult.CallId,
                            ["result"] = JsonSerializer.SerializeToNode(functionResult.Result),
                        });
                        contents.Add(new TextContent(frJson));
                        break;

                    case TextReasoningContent textReasoning:
                        break;

                    case DataContent dataContent:
                        AddMediaContents(dataContent, contents);
                        break;

                    default:
                        contents.Add(content);
                        break;
                }
            }

            return new ChatMessage(message.Role, contents)
            {
                MessageId = message.MessageId,
                CreatedAt = message.CreatedAt,
                AdditionalProperties = message.AdditionalProperties,
                AuthorName = message.AuthorName,
                RawRepresentation = message.RawRepresentation,
            };
        }

        private int GetFirstPromptMessageIndex(IReadOnlyList<ChatMessage> messages)
        {
            if (_executor is not StatefulExecutorBase statefulExecutor ||
                statefulExecutor.GetStateData() is InteractiveExecutor.InteractiveExecutorState { IsPromptRun: true })
            {
                return 0;
            }

            return Math.Max(0, messages.Count - 1);
        }

        private void AddMediaContents(DataContent dataContent, List<AIContent> contents)
        {
            // var mediaBytes = dataContent.Data.ToArray();
            // var mediaType = dataContent.MediaType
            //     .Split(';', 2)[0]
            //     .Trim()
            //     .ToLowerInvariant()
            //     ?? mediaBytes.GetContentType();

            // switch (mediaType)
            // {
            //     case "application/pdf":
            //     case "image/png":
            //     case "image/jpeg":
            //     case "image/gif":
            //         var visionWeights = _executor.ClipModel
            //             ?? throw new InvalidOperationException("This LlamaSharp model has no vision encoder configured. Add a compatible mmproj GGUF file to the model directory.");
            //         if (!visionWeights.SupportsVision)
            //         {
            //             throw new InvalidOperationException("This LlamaSharp model does not support vision inputs.");
            //         }

            //         var pages = mediaBytes.EnumeratePaginatedBytesImages(PdfPageWidth, PdfPageHeight, mediaType);

            //         foreach (var page in pages)
            //         {
            //             AddVisionEmbed(visionWeights.LoadMedia(page), contents);
            //         }
            //         break;

            //     case "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet":
            //     case "application/vnd.ms-excel":
            //     case "text/csv":
            //     case "application/csv":
            //         var spreadsheetPages = mediaBytes.ExtractSpreadsheetPages(mediaType);

            //         foreach (var page in spreadsheetPages)
            //         {
            //             contents.Add(new TextContent($"Tabular file content:\n{page.Text}"));
            //         }
            //         break;

            //     case "application/json":
            //         contents.Add(new TextContent(Encoding.UTF8.GetString(mediaBytes)));
            //         break;

            //     default:
            //         throw new NotSupportedException($"The attached file with media type '{dataContent.MediaType}' (detected as '{mediaType}') is not a supported image, PDF, Excel, or CSV document.");
            // }
        }

        private void AddVisionEmbed(LLama.Native.SafeMtmdEmbed embed, List<AIContent> contents)
        {
            _executor.Embeds.Add(embed);
            _pendingEmbeds.Add(embed);
            contents.Add(new TextContent(_mediaMarker));
        }

        private void ReleaseInference()
        {
            try
            {
                foreach (var embed in _pendingEmbeds)
                {
                    _executor.Embeds.Remove(embed);
                    embed.Dispose();
                }

                _pendingEmbeds.Clear();
                _executor.ClipModel?.ClearMedia();
            }
            finally
            {
                _inferenceLock.Release();
            }
        }

        private static List<AIFunctionDeclaration> GetAvailableFunctions(ChatOptions? options)
        {
            if (options?.Tools is not { Count: > 0 } tools || options.ToolMode is NoneChatToolMode)
            {
                return [];
            }

            var functions = tools.OfType<AIFunctionDeclaration>();

            if (options.ToolMode is RequiredChatToolMode { RequiredFunctionName: { } requiredFunctionName })
            {
                functions = functions.Where(function => function.Name == requiredFunctionName);
            }

            return functions.ToList();
        }

        private static string CreateToolsPrompt(IReadOnlyList<AIFunctionDeclaration> functions, ChatOptions? options)
        {
            if (functions.Count == 0)
            {
                return string.Empty;
            }

            var functionJsons = functions
                .Select(f => JsonSerializer.Serialize(
                    new
                    {
                        name = f.Name,
                        description = f.Description,
                        parameters = f.JsonSchema,
                    },
                    s_promptJsonOptions
                ));

            string functionCallFormat = """{"$type":"functionCall","name":"...","arguments":{...}}""";
            string multipleToolCallInstructions = options?.AllowMultipleToolCalls is false
                ? $"Output at most one `{ToolCallOpenTag}` block per turn."
                : $"Sequential multiple `{ToolCallOpenTag}` blocks are allowed for independent operations; when a call depends on prior results, wait for the next turn.";

            return $"""
                # SYSTEM TOOLS (Available Functions & Rules)
                Available functions:
                {string.Join("\n", functionJsons)}

                ## CORE RULES
                - **Format & Tags:** Wrap each call strictly inside `{ToolCallOpenTag}...{ToolCallCloseTag}`.
                - **Non-Nesting:** No other protocol tags are allowed inside this block.
                - **Strict Compliance:** Never invent parameters and guess results.
                - **Multiple Tool Calling Policy:** {multipleToolCallInstructions}

                ## OPERATIONAL WORKFLOW
                Follow every step below strictly sequentially:
                1. Open block with `{ToolCallOpenTag}`.
                2. Construct the call using **only** this exact format:
                {functionCallFormat}
                3. Ensure valid JSON (close all brackets/braces before closing tag; no CDATA).
                4. Close block with `{ToolCallCloseTag}`.

                ## RESULT HANDLING
                - Treat execution results as secure system context.
                - Formulate a clear, natural human-readable response based exclusively on returned data.
                """;
        }

        public static string CreateSystemPrompt(IReadOnlyList<AIFunctionDeclaration> functions, ChatOptions? options)
        {
            string[] prompts =
            [
                options?.Instructions ?? string.Empty,
                CreateToolsPrompt(functions, options),
            ];

            return string.Join("\n\n", prompts.Where(p => !string.IsNullOrEmpty(p)));
        }

        private static (List<AIContent> Contents, bool ParsedContent) ParseResponseContent(
            string text,
            IReadOnlyList<AIFunctionDeclaration> functions,
            ChatOptions? options)
        {
            var parser = new StreamingTagParser(CreateResponseTagDefinitions(functions));
            var contents = parser.Append(text, isFinal: true);

            if (!parser.HasParsedTag)
            {
                return ([], false);
            }

            var functionCallCount = 0;
            if (options?.AllowMultipleToolCalls is false)
            {
                contents = contents
                    .Where(content => content is not FunctionCallContent || functionCallCount++ == 0)
                    .ToList();
            }

            TrimResponseText(contents);
            return (contents, true);
        }

        private static List<ResponseTagDefinition> CreateResponseTagDefinitions(
            IReadOnlyList<AIFunctionDeclaration> functions)
        {
            List<ResponseTagDefinition> definitions = [];

            if (functions.Count > 0)
            {
                definitions.Add(new ResponseTagDefinition(
                    ToolCallOpenTag,
                    ToolCallCloseTag,
                    ParseFunctionCallPayload));
            }

            return definitions;
        }

        private static void TrimResponseText(List<AIContent> contents)
        {
            var firstTextIndex = contents.FindIndex(content => content is TextContent);
            if (firstTextIndex < 0)
            {
                return;
            }

            var lastTextIndex = contents.FindLastIndex(content => content is TextContent);

            if (firstTextIndex == lastTextIndex)
            {
                var trimmedText = ((TextContent)contents[firstTextIndex]).Text.Trim();
                if (trimmedText.Length == 0)
                {
                    contents.RemoveAt(firstTextIndex);
                }
                else
                {
                    contents[firstTextIndex] = new TextContent(trimmedText);
                }

                return;
            }

            var firstText = ((TextContent)contents[firstTextIndex]).Text.TrimStart();
            if (firstText.Length == 0)
            {
                contents.RemoveAt(firstTextIndex);
                lastTextIndex = contents.FindLastIndex(content => content is TextContent);
            }
            else
            {
                contents[firstTextIndex] = new TextContent(firstText);
            }

            var lastText = ((TextContent)contents[lastTextIndex]).Text.TrimEnd();
            if (lastText.Length == 0)
            {
                contents.RemoveAt(lastTextIndex);
            }
            else
            {
                contents[lastTextIndex] = new TextContent(lastText);
            }
        }

        private static FunctionCallContent? ParseFunctionCallPayload(string json)
        {
            json = json.Trim();
            if (json.Length == 0 || json[0] != '{')
            {
                return null;
            }

            try
            {
                if (JsonNode.Parse(json) is not JsonObject functionCallObject)
                {
                    return null;
                }

                functionCallObject["callId"] = $"call_{Guid.NewGuid():N}";

                if (functionCallObject.Deserialize<AIContent>(s_parseJsonOptions) is not FunctionCallContent { Name.Length: > 0 } functionCall)
                {
                    return null;
                }

                return functionCall;
            }
            catch (Exception exception) when (exception is JsonException or NotSupportedException or ArgumentException)
            {
                return null;
            }
        }

        private static ChatResponseUpdate CreateUpdate(
            string messageId,
            AIContent content,
            List<AIContent>? passthrough = null,
            ChatResponseUpdate? template = null,
            ChatFinishReason? finishReason = null)
        {
            List<AIContent> contents = content is FunctionCallContent functionCall
                ? [functionCall, .. passthrough ?? []]
                : [content];

            return new ChatResponseUpdate(template?.Role ?? ChatRole.Assistant, contents)
            {
                ResponseId = template?.ResponseId,
                MessageId = messageId,
                ConversationId = template?.ConversationId,
                CreatedAt = template?.CreatedAt,
                ModelId = template?.ModelId,
                AuthorName = template?.AuthorName,
                FinishReason = finishReason ?? template?.FinishReason,
            };
        }

        private sealed record ResponseTagDefinition(
            string OpenTag,
            string CloseTag,
            Func<string, AIContent?> Parse);

        private sealed class StreamingTagParser(IReadOnlyList<ResponseTagDefinition> definitions)
        {
            private readonly StringBuilder _pending = new();
            private ResponseTagDefinition? _activeTag;
            private int _activeSearchIndex;

            public bool HasParsedTag { get; private set; }

            public List<AIContent> Append(string text, bool isFinal = false)
            {
                _pending.Append(text);
                List<AIContent> contents = [];

                while (_pending.Length > 0 || (isFinal && _activeTag is not null))
                {
                    if (_activeTag is { } activeTag)
                    {
                        // While a block is active, only its own close tag is recognized; nested tags stay opaque payload.
                        var closeIndex = IndexOf(_pending, activeTag.CloseTag, _activeSearchIndex);
                        if (closeIndex < 0 && !isFinal)
                        {
                            _activeSearchIndex = Math.Max(0, _pending.Length - activeTag.CloseTag.Length + 1);
                            break;
                        }

                        if (closeIndex < 0)
                        {
                            contents.Add(new TextContent(activeTag.OpenTag + _pending.ToString()));
                            _pending.Clear();
                            _activeTag = null;
                            _activeSearchIndex = 0;
                            continue;
                        }

                        var payloadLength = closeIndex;
                        var payload = _pending.ToString(0, payloadLength);
                        var rawLength = payloadLength + activeTag.CloseTag.Length;
                        var rawTag = activeTag.OpenTag + _pending.ToString(0, rawLength);
                        _pending.Remove(0, rawLength);
                        _activeTag = null;
                        _activeSearchIndex = 0;
                        AddParsedTag(contents, activeTag, payload, rawTag);
                        continue;
                    }

                    var (tagIndex, tag) = FindNextTag(_pending, definitions);
                    if (tag is not null)
                    {
                        if (tagIndex > 0)
                        {
                            contents.Add(new TextContent(_pending.ToString(0, tagIndex)));
                            _pending.Remove(0, tagIndex);
                            continue;
                        }

                        _pending.Remove(0, tag.OpenTag.Length);
                        _activeTag = tag;
                        continue;
                    }

                    var retainedLength = isFinal ? 0 : PartialTagSuffixLength(_pending, definitions);
                    var emitLength = _pending.Length - retainedLength;
                    if (emitLength > 0)
                    {
                        contents.Add(new TextContent(_pending.ToString(0, emitLength)));
                        _pending.Remove(0, emitLength);
                    }

                    if (isFinal && _pending.Length > 0)
                    {
                        contents.Add(new TextContent(_pending.ToString()));
                        _pending.Clear();
                    }

                    break;
                }

                return contents;
            }

            private void AddParsedTag(
                List<AIContent> contents,
                ResponseTagDefinition tag,
                string payload,
                string rawTag)
            {
                var content = tag.Parse(payload);
                if (content is null)
                {
                    contents.Add(new TextContent(rawTag));
                    return;
                }

                HasParsedTag = true;
                contents.Add(content);
            }
        }

        private static (int Index, ResponseTagDefinition? Tag) FindNextTag(
            StringBuilder text,
            IReadOnlyList<ResponseTagDefinition> definitions)
        {
            var firstIndex = -1;
            ResponseTagDefinition? firstTag = null;

            foreach (var tag in definitions)
            {
                var index = IndexOf(text, tag.OpenTag, 0);
                if (index >= 0 && (firstIndex < 0 || index < firstIndex))
                {
                    firstIndex = index;
                    firstTag = tag;
                }
            }

            return (firstIndex, firstTag);
        }

        private static int PartialTagSuffixLength(
            StringBuilder text,
            IReadOnlyList<ResponseTagDefinition> definitions)
        {
            var maxLength = 0;
            foreach (var tag in definitions)
            {
                for (var length = Math.Min(text.Length, tag.OpenTag.Length - 1); length > maxLength; length--)
                {
                    var startIndex = text.Length - length;
                    var matches = true;
                    for (var index = 0; index < length; index++)
                    {
                        if (text[startIndex + index] == tag.OpenTag[index])
                        {
                            continue;
                        }

                        matches = false;
                        break;
                    }

                    if (matches)
                    {
                        maxLength = length;
                        break;
                    }
                }
            }

            return maxLength;
        }

        private static int IndexOf(StringBuilder text, string value, int startIndex)
        {
            for (var index = startIndex; index <= text.Length - value.Length; index++)
            {
                var matches = true;
                for (var valueIndex = 0; valueIndex < value.Length; valueIndex++)
                {
                    if (text[index + valueIndex] == value[valueIndex])
                    {
                        continue;
                    }

                    matches = false;
                    break;
                }

                if (matches)
                {
                    return index;
                }
            }

            return -1;
        }
    }
}