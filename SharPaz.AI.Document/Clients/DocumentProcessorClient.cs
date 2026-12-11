using SharPaz.AI.Document.Abstractions;
using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Extensions;
using SharPaz.AI.Document.Models;
using Microsoft.Extensions.Logging;

namespace SharPaz.AI.Document.Services
{
    public class DocumentProcessorClient : IDocumentProcessorClient
    {
        private readonly IEnumerable<IOcrService> _ocrServices;
        private readonly ILogger<DocumentProcessorClient> _logger;

        public DocumentProcessorClient
        (
            IEnumerable<IOcrService> ocrServices,
            ILogger<DocumentProcessorClient> logger
        )
        {
            _ocrServices = ocrServices;
            _logger = logger;
        }

        public async Task<List<DocumentPageModel>> ExtractPlainAsync(Stream stream, AIDocumentConfiguration documentConfiguration, CancellationToken? cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);
            cancellationToken?.ThrowIfCancellationRequested();

            var documentBytes = await stream.ToBytesAsync(cancellationToken ?? CancellationToken.None);
            var contentType = documentBytes.GetContentType();
            cancellationToken?.ThrowIfCancellationRequested();
            var ocrService = _ocrServices.FirstOrDefault(reader => reader.CanRead(contentType)) ?? throw new NotSupportedException($"The document content type '{contentType}' is not supported.");
            _logger.LogInformation("Starting plain read with {DocumentReader}.", ocrService.GetType().Name);
            using var documentStream = new MemoryStream(documentBytes, 0, documentBytes.Length, writable: false, publiclyVisible: true);
            var result = await ocrService.ExtractPlainAsync(documentStream, documentConfiguration, cancellationToken);
            _logger.LogInformation("Completed plain read with {DocumentReader}.", ocrService.GetType().Name);
            return result;
        }
    }
}