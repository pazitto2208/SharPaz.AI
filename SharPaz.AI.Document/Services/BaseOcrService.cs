using SharPaz.AI.Document.Abstractions;
using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Extensions;
using SharPaz.AI.Document.Models;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.Document.Services
{
    public abstract class BaseOcrService : IOcrService
    {
        private readonly string[] _allowedContentTypes;
        private readonly IServiceProvider? _serviceProvider;

        public BaseOcrService
        (
            string[] allowedContentTypes
        )
        {
            _allowedContentTypes = allowedContentTypes;
        }

        public BaseOcrService
        (
            string[] allowedContentTypes,
            IServiceProvider serviceProvider
        )
        {
            _allowedContentTypes = allowedContentTypes;
            _serviceProvider = serviceProvider;
        }

        public bool CanRead(Stream stream, CancellationToken? cancellationToken = default)
        {
            cancellationToken?.ThrowIfCancellationRequested();
            return CanRead(stream.GetContentType());
        }

        public bool CanRead(string contentType, CancellationToken? cancellationToken = default)
        {
            cancellationToken?.ThrowIfCancellationRequested();
            return _allowedContentTypes.Contains(contentType);
        }

        public IOcrProvider GetOcrProvider(AIDocumentConfiguration documentConfiguration)
        {
            var ocrProvider = _serviceProvider?
                .GetKeyedServices<IOcrProvider>(documentConfiguration.ApiConfiguration.ApiType.ServiceKey)
                .SingleOrDefault()
                ?? throw new NotSupportedException($"The OCR provider for API type '{documentConfiguration.ApiConfiguration.ApiType.ServiceKey}' is not supported.");

            return ocrProvider;
        }
        
        public abstract Task<List<DocumentPageModel>> ExtractPlainAsync(Stream stream, AIDocumentConfiguration documentConfiguration, CancellationToken? cancellationToken = default);
    }
}