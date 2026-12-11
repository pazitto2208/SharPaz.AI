using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Models;

namespace SharPaz.AI.Document.Abstractions
{
    public interface IDocumentProcessorClient
    {
        Task<List<DocumentPageModel>> ExtractPlainAsync(Stream stream, AIDocumentConfiguration documentConfiguration, CancellationToken? cancellationToken = default);
    }
}