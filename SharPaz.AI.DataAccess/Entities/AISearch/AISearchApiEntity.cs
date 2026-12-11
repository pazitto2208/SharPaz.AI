namespace SharPaz.AI.DataAccess.Entities.AISearch;

public sealed class AISearchApiEntity : BaseEntity
{
    public required string Name { get; set; }
    public required string ApiType { get; set; }
    public string? Endpoint { get; set; }
    public string? ApiKey { get; set; }
}
