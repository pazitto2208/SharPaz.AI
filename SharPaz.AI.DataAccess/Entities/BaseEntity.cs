namespace SharPaz.AI.DataAccess.Entities
{
    public class BaseEntity
    {
        public required Guid Id { get; set; }
        public required DateTimeOffset CreatedAt { get; set; }
    }
}
