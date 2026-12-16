using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Agents.Models.AIAgent;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;
using OpenAI.Responses;
using System.ClientModel;

namespace SharPaz.AI.Agents.Factories;

public class OpenAIAgentFactory : IAIAgentFactory
{
    public AIAgent CreateChatAgent(ChatClientAgentOptions chatClientAgentOptions, AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(chatClientAgentOptions);
        ArgumentNullException.ThrowIfNull(chatClientAgentOptions.ChatOptions);
        ArgumentException.ThrowIfNullOrWhiteSpace(chatClientAgentOptions.ChatOptions.ModelId);

        OpenAIClient openAIClient = CreateOpenAIClient(aiAgentModelConfiguration.Endpoint, aiAgentModelConfiguration.ApiKey);
        string modelId = chatClientAgentOptions.ChatOptions.ModelId;

        if (!IsOfficialOpenAIEndpoint(aiAgentModelConfiguration.Endpoint))
        {
            IChatClient chatClient = openAIClient.GetChatClient(modelId).AsIChatClient();
            return chatClient.AsAIAgent(options: chatClientAgentOptions);
        }

#pragma warning disable OPENAI001, MAAI001 // The Responses API is required for tool calls with reasoning models.
        ResponsesClient responsesClient = openAIClient.GetResponsesClient();

        AIAgent agent = responsesClient.AsAIAgent(
            chatClientAgentOptions,
            model: modelId,
            clientFactory: _ => responsesClient.AsIChatClientWithStoredOutputDisabled(modelId)
        );
#pragma warning restore OPENAI001, MAAI001
        return agent;
    }

    public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.ModelId);

        OpenAIClient openAIClient = CreateOpenAIClient(aiAgentModelConfiguration.Endpoint, aiAgentModelConfiguration.ApiKey);
        EmbeddingClient embeddingClient = openAIClient.GetEmbeddingClient(aiAgentModelConfiguration.ModelId);

        return embeddingClient.AsIEmbeddingGenerator();
    }

    private static bool IsOfficialOpenAIEndpoint(string? endpoint)
    {
        return endpoint is null ||
            Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) &&
            string.Equals(uri.Host, "api.openai.com", StringComparison.OrdinalIgnoreCase);
    }

    private static OpenAIClient CreateOpenAIClient(string? endpoint, string? apiKey)
    {
        Uri uri;
        if (endpoint is null)
        {
            uri = new Uri("https://api.openai.com/v1/");
        }
        else
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
            uri = new Uri(endpoint, UriKind.Absolute);
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                throw new ArgumentException("The OpenAI endpoint must use HTTP or HTTPS.", nameof(endpoint));
        }

        if (string.Equals(uri.Host, "api.openai.com", StringComparison.OrdinalIgnoreCase))
            ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);

        OpenAIClientOptions options = new()
        {
            Endpoint = uri,
        };

        // Unauthenticated OpenAI-compatible servers still require a non-empty SDK credential.
        return new OpenAIClient(new ApiKeyCredential(apiKey ?? "not-required"), options);
    }

#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
    public IImageGenerator CreateImageGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
    {
        throw new NotImplementedException();
    }
}
