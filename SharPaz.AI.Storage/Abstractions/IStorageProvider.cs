using SharPaz.AI.Storage.Configurations;

namespace SharPaz.AI.Storage.Abstractions
{
    public interface IStorageProvider
    {
        Task<Stream> DownloadAsync(StorageApiConfiguration apiConfiguration, string container, string path, CancellationToken cancellationToken = default);
        Task UploadAsync(StorageApiConfiguration apiConfiguration, string containerName, string path, Stream content, CancellationToken cancellationToken = default);
        Task DeleteAsync(StorageApiConfiguration apiConfiguration, string container, string path, CancellationToken cancellationToken = default);
    }
}
