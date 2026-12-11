using System.ComponentModel.DataAnnotations;
using SharPaz.AI.Application.Enums.AISearch;

namespace SharPaz.AI.Application.Dtos.AISearch;

public sealed class AISearchIndexingDto
{
    [Required]
    public required Guid Id { get; set; }

    [Required]
    public required Guid AISearchId { get; set; }

    [Required]
    public required Guid DocumentId { get; set; }

    [Required, StringLength(255, MinimumLength = 1)]
    public required string DocumentName { get; set; }

    [Required]
    public required AISearchIndexingStatusEnum Status { get; set; }

    [Range(1, int.MaxValue)]
    public int? PageCount { get; set; }

    [Range(1, int.MaxValue)]
    public int? ChunkCount { get; set; }

    [StringLength(4000)]
    public string? ErrorMessage { get; set; }

    [Required]
    public required DateTimeOffset CreatedAt { get; set; }
}
