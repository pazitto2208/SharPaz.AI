using System.Runtime.CompilerServices;
using System.Text.Json;
using A2A;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace SharPaz.AI.Agents.Extensions
{
    public static class CustomMicrosoftAIExtension
    {
        public static AIAgent AsCustomAIAgent(
            this IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
            string name,
            string description)
        {
            ArgumentNullException.ThrowIfNull(embeddingGenerator);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(description);

            return new EmbeddingGeneratorAIAgent(embeddingGenerator, name, description);
        }

#pragma warning disable MEAI001 // Image generation APIs are experimental in Microsoft.Extensions.AI.
        public static AIAgent AsCustomAIAgent(
            this IImageGenerator imageGenerator,
            string name,
            string description)
        {
            ArgumentNullException.ThrowIfNull(imageGenerator);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(description);

            return new ImageGeneratorAIAgent(imageGenerator, name, description);
        }
#pragma warning restore MEAI001

        private sealed class EmbeddingGeneratorAIAgent(
            IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
            string name,
            string description) : AIAgent
        {
            public override string Name => name;
            public override string Description => description;

            protected override ValueTask<AgentSession> CreateSessionCoreAsync(CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return ValueTask.FromResult<AgentSession>(new EmbeddingAgentSession());
            }

            protected override ValueTask<JsonElement> SerializeSessionCoreAsync(
                AgentSession session,
                JsonSerializerOptions? jsonSerializerOptions = null,
                CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return ValueTask.FromResult(session.StateBag.Serialize());
            }

            protected override ValueTask<AgentSession> DeserializeSessionCoreAsync(
                JsonElement serializedState,
                JsonSerializerOptions? jsonSerializerOptions = null,
                CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return ValueTask.FromResult<AgentSession>(new EmbeddingAgentSession(AgentSessionStateBag.Deserialize(serializedState)));
            }

            protected override async Task<AgentResponse> RunCoreAsync(
                IEnumerable<ChatMessage> messages,
                AgentSession? session = null,
                AgentRunOptions? options = null,
                CancellationToken cancellationToken = default)
            {
                List<AIContent> contents = [];
                await foreach (var update in RunCoreStreamingAsync(messages, session, options, cancellationToken))
                {
                    contents.AddRange(update.Contents);
                }

                return new AgentResponse(new ChatMessage(ChatRole.Assistant, contents)
                {
                    MessageId = Guid.NewGuid().ToString(),
                    AuthorName = Name,
                    CreatedAt = DateTimeOffset.UtcNow
                });
            }

            protected override async IAsyncEnumerable<AgentResponseUpdate> RunCoreStreamingAsync(
                IEnumerable<ChatMessage> messages,
                AgentSession? session = null,
                AgentRunOptions? options = null,
                [EnumeratorCancellation] CancellationToken cancellationToken = default)
            {
                ArgumentNullException.ThrowIfNull(messages);
                cancellationToken.ThrowIfCancellationRequested();
                var latestUserMessage = messages.
                    LastOrDefault(message => message.Role == ChatRole.User);

                var inputContents = latestUserMessage?.Contents
                    .OfType<TextContent>()
                    .Where(content => !string.IsNullOrWhiteSpace(content.Text))
                    .ToList();

                if (inputContents is null || inputContents.Count == 0)
                {
                    throw new ArgumentException("At least one non-empty text part is required to generate embeddings.", nameof(messages));
                }

                string mergedText = string.Join("\n", inputContents.Select(content => content.Text));
                var messageId = Guid.NewGuid().ToString();

                var embedding = await embeddingGenerator.GenerateAsync(mergedText, cancellationToken: cancellationToken);
                var data = JsonSerializer.SerializeToElement(embedding.Vector);
                var part = Part.FromData(data);
                part.Metadata = new Dictionary<string, JsonElement>
                {
                    ["inputPart"] = JsonSerializer.SerializeToElement(mergedText, A2A.A2AJsonUtilities.DefaultOptions)
                };

                yield return new AgentResponseUpdate
                {
                    MessageId = messageId,
                    AuthorName = Name,
                    Role = ChatRole.Assistant,
                    Contents = [
                        new TextContent(@$"```json${JsonSerializer.Serialize(data)}```")
                    ]
                };
            }

            private sealed class EmbeddingAgentSession : AgentSession
            {
                public EmbeddingAgentSession() { }

                public EmbeddingAgentSession(AgentSessionStateBag stateBag) : base(stateBag) { }
            }
        }

#pragma warning disable MEAI001 // Image generation APIs are experimental in Microsoft.Extensions.AI.
        private sealed class ImageGeneratorAIAgent(
            IImageGenerator imageGenerator,
            string name,
            string description) : AIAgent
        {
            public override string Name => name;
            public override string Description => description;

            protected override ValueTask<AgentSession> CreateSessionCoreAsync(
                CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return ValueTask.FromResult<AgentSession>(new ImageGeneratorAgentSession());
            }

            protected override ValueTask<JsonElement> SerializeSessionCoreAsync(
                AgentSession session,
                JsonSerializerOptions? jsonSerializerOptions = null,
                CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return ValueTask.FromResult(session.StateBag.Serialize());
            }

            protected override ValueTask<AgentSession> DeserializeSessionCoreAsync(
                JsonElement serializedState,
                JsonSerializerOptions? jsonSerializerOptions = null,
                CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return ValueTask.FromResult<AgentSession>(
                    new ImageGeneratorAgentSession(AgentSessionStateBag.Deserialize(serializedState)));
            }

            protected override async Task<AgentResponse> RunCoreAsync(
                IEnumerable<ChatMessage> messages,
                AgentSession? session = null,
                AgentRunOptions? options = null,
                CancellationToken cancellationToken = default)
            {
                List<AIContent> contents = [];
                await foreach (var update in RunCoreStreamingAsync(messages, session, options, cancellationToken))
                {
                    contents.AddRange(update.Contents);
                }

                return new AgentResponse(new ChatMessage(ChatRole.Assistant, contents)
                {
                    MessageId = Guid.NewGuid().ToString(),
                    AuthorName = Name,
                    CreatedAt = DateTimeOffset.UtcNow
                });
            }

            protected override async IAsyncEnumerable<AgentResponseUpdate> RunCoreStreamingAsync(
                IEnumerable<ChatMessage> messages,
                AgentSession? session = null,
                AgentRunOptions? options = null,
                [EnumeratorCancellation] CancellationToken cancellationToken = default)
            {
                ArgumentNullException.ThrowIfNull(messages);
                cancellationToken.ThrowIfCancellationRequested();

                var userMessage = messages.LastOrDefault(message => message.Role == ChatRole.User)
                    ?? throw new ArgumentException("At least one user message is required.", nameof(messages));

                var prompt = string.Join(
                    "\n",
                    userMessage.Contents
                        .OfType<TextContent>()
                        .Select(content => content.Text)
                        .Where(text => !string.IsNullOrWhiteSpace(text)));

                if (string.IsNullOrWhiteSpace(prompt))
                {
                    throw new ArgumentException("At least one non-empty text part is required to generate an image.", nameof(messages));
                }

                var originalImages = userMessage.Contents
                    .Where(IsImageContent)
                    .ToList();
                var response = await imageGenerator.GenerateAsync(
                    new ImageGenerationRequest(prompt, originalImages),
                    cancellationToken: cancellationToken);

                if (response.Contents.Count == 0)
                {
                    throw new InvalidOperationException("The image generator returned no content.");
                }

                yield return new AgentResponseUpdate
                {
                    MessageId = Guid.NewGuid().ToString(),
                    AuthorName = Name,
                    Role = ChatRole.Assistant,
                    Contents = response.Contents
                };
            }

            private static bool IsImageContent(AIContent content) => content switch
            {
                DataContent dataContent => dataContent.MediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase),
                UriContent uriContent => uriContent.MediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase),
                _ => false
            };

            private sealed class ImageGeneratorAgentSession : AgentSession
            {
                public ImageGeneratorAgentSession() { }

                public ImageGeneratorAgentSession(AgentSessionStateBag stateBag) : base(stateBag) { }
            }
        }
#pragma warning restore MEAI001
    }
}