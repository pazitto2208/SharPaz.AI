using System.Text.Json.Serialization;

namespace SharPaz.AI.Application.Enums.AISearch;

[JsonConverter(typeof(JsonStringEnumConverter<AISearchIndexingStatusEnum>))]
public enum AISearchIndexingStatusEnum
{
    Pending,
    Reading,
    Read,
    Chunking,
    Chunked,
    Indexing,
    Completed,
    Error,
}
