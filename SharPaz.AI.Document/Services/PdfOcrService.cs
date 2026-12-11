using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Models;

namespace SharPaz.AI.Document.Services
{
    public class PdfOcrService : BaseOcrService
    {
        public PdfOcrService
        (
            IServiceProvider serviceProvider
        ) : base
        (
            ["application/pdf"],
            serviceProvider
        )
        {
            
        }

        public override Task<List<DocumentPageModel>> ExtractPlainAsync(Stream stream, AIDocumentConfiguration documentConfiguration, CancellationToken? cancellationToken = null)
        {
            var provider = GetOcrProvider(documentConfiguration);
            return provider.ExtractPlainAsync(stream, documentConfiguration, cancellationToken);
        }
    }
}