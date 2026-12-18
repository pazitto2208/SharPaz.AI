using System.Text;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using SharPaz.AI.Document.Extensions;

namespace SharPaz.AI.Application.AIContextProviders
{
    public class SafeAIContentProvider : AIContextProvider
    {
        protected override async ValueTask<AIContext> InvokingCoreAsync(InvokingContext context, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<ChatMessage> newChatMessages = [];

            foreach (var message in context.AIContext.Messages ?? [])
            {
                if (message.Contents.Count == 0) continue;

                List<AIContent> newAiContents = [];

                foreach (var content in message.Contents)
                {
                    if (content is TextReasoningContent textReasoningContent)
                    {
                        newAiContents.Add(new TextContent($"Reasoning text: {textReasoningContent.Text}"));
                    }
                    else if (content is DataContent dataContent)
                    {
                        var mediaBytes = dataContent.Data.ToArray();
                        var mediaType = dataContent.MediaType
                            .Split(';', 2)[0]
                            .Trim()
                            .ToLowerInvariant()
                            ?? mediaBytes.GetContentType();

                        switch (mediaType)
                        {
                            case "application/pdf":
                            case "image/png":
                            case "image/jpeg":
                            case "image/gif":
                                var pages = mediaBytes.EnumeratePaginatedBytesImages(320, 427, mediaType);

                                foreach (var page in pages)
                                {
                                    newAiContents.Add(new DataContent(page, "image/png")
                                    {
                                        AdditionalProperties = content.AdditionalProperties,
                                        Annotations = content.Annotations
                                    });
                                }
                                break;

                            case "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet":
                            case "application/vnd.ms-excel":
                            case "text/csv":
                            case "application/csv":
                                var spreadsheetPages = mediaBytes.ExtractSpreadsheetPages(mediaType);

                                foreach (var page in spreadsheetPages)
                                {
                                    newAiContents.Add(new TextContent(page.Text)
                                    {
                                        AdditionalProperties = content.AdditionalProperties,
                                        Annotations = content.Annotations
                                    });
                                }
                                break;

                            case "application/json":
                                newAiContents.Add(new TextContent(Encoding.UTF8.GetString(mediaBytes))
                                {
                                    AdditionalProperties = content.AdditionalProperties,
                                    Annotations = content.Annotations
                                });
                                break;

                            default:
                                newAiContents.Add(new TextContent($"The attached file with media type '{dataContent.MediaType}' (detected as '{mediaType}') is not a supported file."));
                                break;
                        }
                    }
                    else
                    {
                        newAiContents.Add(content);
                    }
                }

                if (newAiContents.Count == 0) continue;

                message.Contents = newAiContents;
                newChatMessages.Add(message);
            }

            return new()
            {
                Instructions = context.AIContext.Instructions,
                Messages = newChatMessages,
                Tools = context.AIContext.Tools
            };
        }
    }
}