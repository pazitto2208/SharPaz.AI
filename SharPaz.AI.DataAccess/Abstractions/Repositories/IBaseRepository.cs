namespace SharPaz.AI.DataAccess.Abstractions.Repositories;

using SharPaz.AI.DataAccess.Entities;
using SharPaz.AI.DataAccess.Configurations;

public interface IBaseRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default);
    Task<List<T>> GetAllAsync(DatabaseConfiguration databaseConfiguration, CancellationToken cancellationToken = default);
    Task InsertOneAsync(DatabaseConfiguration databaseConfiguration, T entity, CancellationToken cancellationToken = default);
    Task UpdateOneAsync(DatabaseConfiguration databaseConfiguration, T entity, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(DatabaseConfiguration databaseConfiguration, Guid id, CancellationToken cancellationToken = default);
}