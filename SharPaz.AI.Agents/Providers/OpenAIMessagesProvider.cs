using SharPaz.AI.Agents.Extensions;
using Microsoft.Agents.AI;

namespace SharPaz.AI.Agents.Providers
{
    public class OpenAIMessagesProvider : AIContextProvider
    {
        protected override async ValueTask<AIContext> InvokingCoreAsync(InvokingContext context, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var openAIMessagesOrdered = (context.AIContext.Messages ?? []).ToList().AsSafeOpenAIChatMessages();

            return new()
            {
                Instructions = context.AIContext.Instructions,
                Messages = openAIMessagesOrdered,
                Tools = context.AIContext.Tools
            };
        }
    }
}