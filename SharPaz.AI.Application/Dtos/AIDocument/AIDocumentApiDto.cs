using System.ComponentModel.DataAnnotations;

namespace SharPaz.AI.Application.Dtos.AIDocument;

public sealed class AIDocumentApiDto
{
    public required Guid Id { get; set; }

    [Required, StringLength(100, MinimumLength = 1)]
    public required string Name { get; set; }

    [Required, StringLength(100, MinimumLength = 1)]
    public required string ApiType { get; set; }

    public bool IsActive { get; set; }

    [Url]
    [StringLength(2048)]
    public string? Endpoint { get; set; }

    [StringLength(4096)]
    public string? ApiKey { get; set; }

    [Required]
    public required DateTimeOffset CreatedAt { get; set; }
}
