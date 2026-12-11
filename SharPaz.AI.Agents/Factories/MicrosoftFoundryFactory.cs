using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using Azure;
using Azure.Identity;
using OpenAI.Embeddings;
using OpenAI.Responses;
using SharPaz.AI.Agents.Models.AIAgent;
using System.ClientModel.Primitives;
using SharPaz.AI.Agents.Abstractions;

namespace SharPaz.AI.Agents.Factories;

public class MicrosoftFoundryFactory : IAIAgentFactory
{
    public AIAgent CreateChatAgent(ChatClientAgentOptions chatClientAgentOptions, AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(chatClientAgentOptions);
        ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.Endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(chatClientAgentOptions.ChatOptions?.ModelId);

        OpenAIClient foundryClient = CreateFoundryClient(aiAgentModelConfiguration.Endpoint, aiAgentModelConfiguration.ApiKey);
        string modelId = chatClientAgentOptions.ChatOptions.ModelId;

#pragma warning disable OPENAI001, MAAI001 // The Responses API is required for tool calls with reasoning models.
        ResponsesClient responsesClient = foundryClient.GetResponsesClient();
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
        ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.Endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.ModelId);

        OpenAIClient foundryClient = CreateFoundryClient(aiAgentModelConfiguration.Endpoint, aiAgentModelConfiguration.ApiKey);
        EmbeddingClient embeddingClient = foundryClient.GetEmbeddingClient(aiAgentModelConfiguration.ModelId);

        return embeddingClient.AsIEmbeddingGenerator();
    }

    private static OpenAIClient CreateFoundryClient(string endpoint, string? apiKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);

        OpenAIClientOptions options = new()
        {
            Endpoint = new Uri(endpoint),
        };

        if (apiKey is not null) return new OpenAIClient(new AzureKeyCredential(apiKey), options);

#pragma warning disable OPENAI001 // Token authentication requires this experimental SDK constructor.
        return new OpenAIClient(
            new BearerTokenPolicy(new DefaultAzureCredential(), "https://ai.azure.com/.default"),
            options);
#pragma warning restore OPENAI001
    }

#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
    public IImageGenerator CreateImageGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
    {
        throw new NotImplementedException();
    }
}