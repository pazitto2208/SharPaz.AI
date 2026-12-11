using System.Text.Json.Serialization;

namespace SharPaz.AI.Application.Enums.AISearch
{
    /// <summary>Specifies how indexed content is matched against a search query.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AISearchTypeEnum>))]
    public enum AISearchTypeEnum
    {
        /// <summary>0: Match the query using full-text search.</summary>
        Text,

        /// <summary>1: Match the query using vector similarity search.</summary>
        Vector,

        /// <summary>2: Combine full-text and vector similarity search.</summary>
        Hybrid
    }
}