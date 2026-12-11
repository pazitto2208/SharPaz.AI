using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Extensions;
using SharPaz.AI.Document.Models;

namespace SharPaz.AI.Document.Services
{
    public class ExcelOcrService : BaseOcrService
    {
        private static readonly string[] SupportedContentTypes =
        [
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "application/vnd.ms-excel",
            "text/csv",
            "application/csv"
        ];

        public ExcelOcrService() : base(SupportedContentTypes)
        {
        }

        public override Task<List<DocumentPageModel>> ExtractPlainAsync(Stream stream, AIDocumentConfiguration documentConfiguration, CancellationToken? cancellationToken = null)
        {
            ArgumentNullException.ThrowIfNull(stream);
            cancellationToken?.ThrowIfCancellationRequested();

            var contentType = stream.GetContentType();
            var worksheets = stream.ToBytes().ExtractSpreadsheetPages(contentType, cancellationToken);
            return Task.FromResult(worksheets);
        }
    }
}