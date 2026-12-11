namespace SharPaz.AI.DataAccess.Entities.AIDocument;

public sealed class AIDocumentApiEntity : BaseEntity
{
    public required string Name { get; set; }
    public required string ApiType { get; set; }
    public bool IsActive { get; set; }
    public string? Endpoint { get; set; }
    public string? ApiKey { get; set; }
}
