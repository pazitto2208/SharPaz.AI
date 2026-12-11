using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Models;

namespace SharPaz.AI.Document.Abstractions
{
    public interface IOcrService
    {
        bool CanRead(string contentType, CancellationToken? cancellationToken = default);
        bool CanRead(Stream stream, CancellationToken? cancellationToken = default);
        Task<List<DocumentPageModel>> ExtractPlainAsync(Stream stream, AIDocumentConfiguration documentConfiguration, CancellationToken? cancellationToken = default);
    }
}