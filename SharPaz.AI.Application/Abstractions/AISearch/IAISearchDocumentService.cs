namespace SharPaz.AI.Application.Abstractions.AISearch
{
    public interface IAISearchDocumentService 
    {
        Task<Guid> UploadAsync(Guid searchId, string filename, Stream stream, CancellationToken cancellationToken = default);
        Task DeleteByParentIdAsync(Guid searchId, Guid parentId, CancellationToken cancellationToken = default);
    }
}