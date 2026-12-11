using SharPaz.AI.Storage.Abstractions;
using SharPaz.AI.Storage.Configurations;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.Storage.Services
{
    public class StorageClient : IStorageClient
    {
        private readonly IServiceProvider _serviceProvider;
        public StorageClient
        (
            IServiceProvider serviceProvider
        )
        {
            _serviceProvider = serviceProvider;
        }

        public Task DeleteAsync(StorageApiConfiguration apiConfiguration, string container, string path, CancellationToken cancellationToken = default)
        {
            var provider = GetStorageProvider(apiConfiguration.ApiType);
            return provider.DeleteAsync(apiConfiguration, container, path, cancellationToken);
        }

        public Task<Stream> DownloadAsync(StorageApiConfiguration apiConfiguration, string container, string path, CancellationToken cancellationToken = default)
        {
            var provider = GetStorageProvider(apiConfiguration.ApiType);
            return provider.DownloadAsync(apiConfiguration, container, path, cancellationToken);
        }

        public Task UploadAsync(StorageApiConfiguration apiConfiguration, string containerName, string path, Stream content, CancellationToken cancellationToken = default)
        {
            var provider = GetStorageProvider(apiConfiguration.ApiType);
            return provider.UploadAsync(apiConfiguration, containerName, path, content, cancellationToken);
        }

        private IStorageProvider GetStorageProvider(StorageApiType apiType)
        {
            var providers = _serviceProvider.GetKeyedServices<IStorageProvider>(apiType.ServiceKey);
            var provider = providers.SingleOrDefault() ?? throw new NotSupportedException($"The storage API type '{apiType.ServiceKey}' is not supported.");
            return provider;
        }
    }
}