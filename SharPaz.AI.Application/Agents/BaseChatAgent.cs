#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Agents.Models.AIAgent;
using SharPaz.AI.Agents.Providers;
using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.AIContextProviders;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace SharPaz.AI.Application.Agents;

public abstract class BaseChatAgent : IAIAgent
{
    private readonly IAIAgentFactory _aiAgentFactory;
    private readonly IAIAgentInstructionsService? _aiAgentInstructionsService;
    private readonly IAIAgentConfigurationService _aiAgentConfigurationService;
    private readonly IAIAgentApiService _aiAgentApiService;
    private readonly IAIAgentOpenApiToolService? _aiAgentOpenApiToolService;
    private readonly ChatOptions _chatOptions;
    private readonly IList<AIContextProvider>? _aiContextProviders;
    private AIAgent? _aiAgent;
    protected SemaphoreSlim InitializationLock { get; } = new(1, 1);
    public abstract string Name { get; }
    public abstract string Description { get; }
    public virtual List<AITool>? Tools => _chatOptions?.Tools?.ToList();

    protected BaseChatAgent(
        IAIAgentFactory aiAgentFactory,
        IAIAgentConfigurationService aiAgentConfigurationService,
        IAIAgentApiService aiAgentApiService,
        IAIAgentOpenApiToolService? aiAgentOpenApiToolService = null,
        ChatOptions? chatOptions = null,
        IList<AIContextProvider>? aiContextProviders = null,
        IAIAgentInstructionsService? aiAgentInstructionsService = null
    )
    {
        ArgumentNullException.ThrowIfNull(aiAgentFactory);
        _aiAgentFactory = aiAgentFactory;
        _aiAgentConfigurationService = aiAgentConfigurationService;
        _aiAgentApiService = aiAgentApiService;
        _aiAgentOpenApiToolService = aiAgentOpenApiToolService;
        _chatOptions = chatOptions ?? new();
        _aiContextProviders = aiContextProviders;
        _aiAgentInstructionsService = aiAgentInstructionsService;
    }

    public async Task<AIAgent> GetChatAgentAsync(CancellationToken cancellationToken = default)
    {
        await InitializationLock.WaitAsync(cancellationToken);
        try
        {
            _aiAgent ??= await GetChatAgentCoreAsync(cancellationToken);
            return _aiAgent;
        }
        finally
        {
            InitializationLock.Release();
        }
    }

    protected virtual async Task<AIAgent> GetChatAgentCoreAsync(CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(_aiAgentFactory);

        List<AIContextProvider> aiContextProviders = [
            .. _aiContextProviders ?? [],
            new RepositoryInstructionsProvider(_aiAgentInstructionsService, Name),
            new SafeAIContentProvider(),
            new OpenAIMessagesProvider(),
        ];

        if (_aiAgentOpenApiToolService is not null)
        {
            aiContextProviders.Add(new OpenApiToolsProvider(_aiAgentOpenApiToolService, Name));
        }

        var aiAgentConfiguration = await _aiAgentConfigurationService.GetActiveByAgentNameAsync(Name, cancellationToken);
        ArgumentNullException.ThrowIfNull(aiAgentConfiguration);

        var aiAgentApi = await _aiAgentApiService.GetByIdAsync(aiAgentConfiguration.AIAgentApiId, cancellationToken);
        ArgumentNullException.ThrowIfNull(aiAgentApi);

        AIAgentModelConfigurationModel aiAgentModelConfigurationModel = new()
        {
            ModelId = aiAgentConfiguration.ModelId,
            Endpoint = aiAgentApi.Endpoint,
            ApiKey = aiAgentApi.Key,
            ApiType = aiAgentApi.ApiType,
            ContextSize = aiAgentConfiguration.ContextSize,
        };

        _chatOptions.MaxOutputTokens = aiAgentConfiguration.MaxOutputTokens;
        _chatOptions.TopK = aiAgentConfiguration.TopK;
        _chatOptions.TopP = aiAgentConfiguration.TopP;
        _chatOptions.PresencePenalty = aiAgentConfiguration.PresencePenalty;
        _chatOptions.ModelId = aiAgentConfiguration.ModelId;
        _chatOptions.Temperature = aiAgentConfiguration.Temperature;

        return _aiAgentFactory.CreateChatAgent(
            chatClientAgentOptions: new ChatClientAgentOptions
            {
                ChatOptions = _chatOptions,
                Name = Name,
                Description = Description,
                AIContextProviders = aiContextProviders
            },
            aiAgentModelConfiguration: aiAgentModelConfigurationModel,
            cancellationToken: cancellationToken
        );
    }

    public Task<IEmbeddingGenerator<string, Embedding<float>>> GetEmbeddingGeneratorAgentAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IImageGenerator> GetImageGeneratorAgentAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
