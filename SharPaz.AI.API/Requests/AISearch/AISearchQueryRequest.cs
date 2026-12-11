using System.ComponentModel.DataAnnotations;
using SharPaz.AI.Application.Enums.AISearch;

namespace SharPaz.AI.API.Requests.AISearch;

public sealed class AISearchQueryRequest
{
    [Required]
    public required string Query { get; init; }

    [Range(1, 100)]
    public int Top { get; init; } = 10;

    [EnumDataType(typeof(AISearchTypeEnum))]
    public AISearchTypeEnum SearchType { get; init; } = AISearchTypeEnum.Vector;
}
