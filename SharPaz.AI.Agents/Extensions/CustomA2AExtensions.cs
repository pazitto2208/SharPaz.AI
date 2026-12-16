using System.Text.Json;
using A2A;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace SharPaz.AI.Agents.Extensions
{
    public static class CustomA2AExtensions
    {
        /// <summary>
        /// Converts a ChatMessage into a custom A2A Message format, preserving its contents and role.
        /// </summary>
        /// <param name="chatMessage"></param>
        /// <returns></returns>
        public static Message ToCustomA2AMessage(this ChatMessage chatMessage)
        {
            ArgumentNullException.ThrowIfNull(chatMessage);

            if (chatMessage.RawRepresentation is Message existingMessage)
            {
                return existingMessage;
            }

            return new Message
            {
                MessageId = chatMessage.MessageId ?? Guid.NewGuid().ToString("N"),
                Parts = chatMessage.Contents
                    .Where(content => content is not TextReasoningContent)
                    .Select(ToCustomPart)
                    .ToList(),
                Role = chatMessage.Role == ChatRole.User ? Role.User : Role.Agent,
            };
        }

        public static ChatMessage ToCustomChatMessage(this Message message)
        {
            ArgumentNullException.ThrowIfNull(message);

            var chatMessage = message.ToChatMessage();
            var contents = chatMessage.Contents
                .Select(content => content is DataContent dataContent
                    ? RestoreFunctionContent(dataContent) ?? content
                    : content)
                .ToList();

            return new ChatMessage(chatMessage.Role, contents)
            {
                MessageId = chatMessage.MessageId,
                CreatedAt = chatMessage.CreatedAt,
                AdditionalProperties = chatMessage.AdditionalProperties,
                AuthorName = chatMessage.AuthorName,
                RawRepresentation = chatMessage.RawRepresentation,
            };
        }

        /// <summary>
        /// Converts an AIContent into a custom A2A Part format, preserving its type and data.
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static Part ToCustomPart(this AIContent content)
        {
            ArgumentNullException.ThrowIfNull(content);

            if (content.RawRepresentation is Part existingPart)
            {
                return existingPart;
            }

            Part part = content switch
            {
                TextContent textContent => Part.FromText(textContent.Text),
                UriContent uriContent => Part.FromUrl(uriContent.Uri.ToString(), uriContent.MediaType),
                DataContent dataContent => Part.FromRaw(dataContent.Data.ToArray(), dataContent.MediaType, dataContent.Name),
                FunctionCallContent or FunctionResultContent =>
                    Part.FromData(JsonSerializer.SerializeToElement(content, AIJsonUtilities.DefaultOptions)),
                _ => Part.FromData(JsonSerializer.SerializeToElement(content, A2A.A2AJsonUtilities.DefaultOptions)),
            };

            return part;
        }

        private static AIContent? RestoreFunctionContent(DataContent dataContent)
        {
            if (!string.Equals(dataContent.MediaType, "application/json", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            try
            {
                using var jsonDocument = JsonDocument.Parse(dataContent.Data);
                if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object ||
                    !jsonDocument.RootElement.TryGetProperty("$type", out var typeElement) ||
                    typeElement.ValueKind != JsonValueKind.String ||
                    typeElement.GetString() is not ("functionCall" or "functionResult"))
                {
                    return null;
                }

                var content = JsonSerializer.Deserialize<AIContent>(dataContent.Data.ToArray(), AIJsonUtilities.DefaultOptions);
                return content is FunctionCallContent || content is FunctionResultContent ? content : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }


        /// <summary>
        /// Converts an AgentResponseUpdate into a custom A2A StreamResponse format, preserving its message contents and role.
        /// </summary>
        /// <param name="responseUpdate"></param>
        /// <returns></returns>
        public static StreamResponse ToCustomStreamResponse(this AgentResponseUpdate responseUpdate)
        {
            ArgumentNullException.ThrowIfNull(responseUpdate);

            return new StreamResponse()
            {
                Message = new()
                {
                    Role = responseUpdate.Role == ChatRole.User ? Role.User : Role.Agent,
                    MessageId = responseUpdate.MessageId ?? Guid.NewGuid().ToString(),
                    Parts = responseUpdate.Contents
                        .Where(content => content is not TextReasoningContent)
                        .Select(c => c.ToCustomPart())
                        .ToList(),
                },
            };
        }


        /// <summary>
        /// Converts a list of chat messages into a format that is safe for OpenAI, ensuring each message has a single content item and ordering function call/result pairs correctly.
        /// </summary>
        /// <param name="messages"></param>
        /// <returns></returns>
        public static List<ChatMessage> AsSafeOpenAIChatMessages(this List<ChatMessage> messages)
        {
            List<ChatMessage> singleContentMessages = [];

            foreach (var message in messages)
            {
                if (message.Contents.Count == 0) continue;
                if (message.MessageId is not null && singleContentMessages.Any(m => m.MessageId == message.MessageId))
                {
                    continue;
                }

                if (message.Contents.Count == 1)
                {
                    message.MessageId ??= Guid.NewGuid().ToString();
                    singleContentMessages.Add(message);
                    continue;
                }

                var textContents = message.Contents.OfType<TextContent>().ToList();

                if (textContents.Count > 0)
                {
                    singleContentMessages.Add(new ChatMessage
                    {
                        MessageId = message.MessageId ?? Guid.NewGuid().ToString(),
                        CreatedAt = message.CreatedAt,
                        Role = message.Role,
                        AdditionalProperties = message.AdditionalProperties,
                        AuthorName = message.AuthorName,
                        RawRepresentation = message.RawRepresentation,
                        Contents = textContents.Cast<AIContent>().ToList()
                    });
                }

                foreach (var content in message.Contents.Except(textContents))
                {
                    singleContentMessages.Add(new ChatMessage
                    {
                        MessageId = Guid.NewGuid().ToString(),
                        CreatedAt = message.CreatedAt,
                        Role = message.Role,
                        AdditionalProperties = message.AdditionalProperties,
                        AuthorName = message.AuthorName,
                        RawRepresentation = message.RawRepresentation,
                        Contents = [content]
                    });
                }
            }

            List<ChatMessage> orderedMessages = [];

            foreach (var message in singleContentMessages)
            {
                var messageContent = message.Contents.FirstOrDefault();

                if (messageContent is null or FunctionResultContent or TextReasoningContent) continue;

                if (messageContent is FunctionCallContent functionCallContent)
                {
                    var functionResultMessage = singleContentMessages.FirstOrDefault(candidate =>
                        candidate.Contents.FirstOrDefault() is FunctionResultContent result && result.CallId == functionCallContent.CallId);
                    if (functionResultMessage is null) continue;

                    orderedMessages.Add(message);
                    orderedMessages.Add(functionResultMessage);
                    continue;
                }

                orderedMessages.Add(message);
            }

            return orderedMessages;
        }
    }
}