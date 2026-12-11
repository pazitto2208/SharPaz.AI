using System.ComponentModel.DataAnnotations;

namespace SharPaz.AI.Application.Dtos.AISearch;

public sealed class AISearchDto
{
    [Required]
    public required Guid Id { get; set; }

    [Required]
    public required Guid AISearchApiId { get; set; }

    [Required, StringLength(50, MinimumLength = 1)]
    [RegularExpression(@"\A[A-Za-z_$]+\z", ErrorMessage = "The name can contain only letters, underscores, and dollar signs.")]
    public required string Name { get; set; }

    [StringLength(500, MinimumLength = 1)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public required int VectorDimensions { get; set; }

    [Required]
    public required DateTimeOffset CreatedAt { get; set; }
}
