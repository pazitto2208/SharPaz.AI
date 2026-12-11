using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Models;

namespace SharPaz.AI.Document.Services
{
    public class ImageOcrService : BaseOcrService
    {
        public ImageOcrService
        (
            IServiceProvider serviceProvider
        ) : base
        (
            ["image/png", "image/jpg", "image/jpeg"],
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