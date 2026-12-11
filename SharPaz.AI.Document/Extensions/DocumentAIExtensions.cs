using Docnet.Core;
using Docnet.Core.Converters;
using Docnet.Core.Models;
using ImageMagick;
using MimeDetective;
using MimeDetective.Definitions;
using ExcelDataReader;
using SharPaz.AI.Document.Models;
using System.Globalization;
using System.Text;

namespace SharPaz.AI.Document.Extensions
{
    public static class DocumentAIExtensions
    {
        public static byte[] ToBytes(this Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            var originalPosition = stream.CanSeek ? stream.Position : (long?)null;
            if (originalPosition.HasValue)
            {
                stream.Position = 0;
            }

            try
            {
                using var memoryStream = new MemoryStream();
                stream.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
            finally
            {
                if (originalPosition.HasValue)
                {
                    stream.Position = originalPosition.Value;
                }
            }
        }

        public static async Task<byte[]> ToBytesAsync(this Stream stream, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);
            cancellationToken.ThrowIfCancellationRequested();

            var originalPosition = stream.CanSeek ? stream.Position : (long?)null;
            if (originalPosition.HasValue)
            {
                stream.Position = 0;
            }

            try
            {
                if (stream.CanSeek)
                {
                    var length = stream.Length;
                    if (length > int.MaxValue)
                    {
                        throw new IOException("The document is too large to process in memory.");
                    }

                    var bytes = GC.AllocateUninitializedArray<byte>((int)length);
                    await stream.ReadExactlyAsync(bytes, cancellationToken).ConfigureAwait(false);
                    return bytes;
                }

                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream, cancellationToken).ConfigureAwait(false);
                return memoryStream.ToArray();
            }
            finally
            {
                if (originalPosition.HasValue)
                {
                    stream.Position = originalPosition.Value;
                }
            }
        }

        public static string GetContentType(this Stream stream)
        {
            return stream.ToBytes().GetContentType();
        }

        public static string GetContentType(this byte[] bytes)
        {
            ArgumentNullException.ThrowIfNull(bytes);

            ContentInspectorBuilder contentInspectorBuilder = new()
            {
                Definitions = DefaultDefinitions.All(),
            };

            var contentInspector = contentInspectorBuilder.Build();
            var contentTypes = contentInspector.Inspect(bytes);
            
            var contentType = contentTypes
                .OrderByDescending(result => result.Points)
                .FirstOrDefault()?.Definition.File.MimeType ?? "application/octet-stream";

            return contentType == "image/jpg" ? "image/jpeg" : contentType;
        }

        public static List<DocumentPageModel> ExtractSpreadsheetPages(
            this byte[] bytes,
            string contentType,
            CancellationToken? cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(bytes);
            ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
            cancellationToken?.ThrowIfCancellationRequested();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using var stream = new MemoryStream(bytes, writable: false);
            using var reader = contentType switch
            {
                "text/csv" or "application/csv" => ExcelReaderFactory.CreateCsvReader(stream, new ExcelReaderConfiguration()),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" or "application/vnd.ms-excel" => ExcelReaderFactory.CreateReader(stream),
                _ => throw new NotSupportedException($"The spreadsheet content type '{contentType}' is not supported.")
            };

            if (contentType is "text/csv" or "application/csv")
            {
                return
                [
                    new DocumentPageModel
                    {
                        PageNumber = 1,
                        Text = ReadWorksheet(reader, cancellationToken)
                    }
                ];
            }

            List<DocumentPageModel> worksheets = [];
            do
            {
                cancellationToken?.ThrowIfCancellationRequested();
                worksheets.Add(new DocumentPageModel
                {
                    PageNumber = worksheets.Count + 1,
                    Text = ReadWorksheet(reader, cancellationToken)
                });
            }
            while (reader.NextResult());

            return worksheets;
        }

        public static IEnumerable<byte[]> EnumeratePaginatedBytesImages(
            this byte[] bytes,
            int pageWidth = 320,
            int pageHeight = 427,
            string? contentType = default,
            CancellationToken? cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(bytes);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageWidth);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageHeight);
            cancellationToken?.ThrowIfCancellationRequested();
            contentType ??= bytes.GetContentType();

            switch (contentType)
            {
                case "application/pdf":
                    using (var library = DocLib.Instance)
                    using (var reader = library.GetDocReader(bytes, new PageDimensions(pageWidth, pageHeight)))
                    {
                        for (var pageNumber = 0; pageNumber < reader.GetPageCount(); pageNumber++)
                        {
                            cancellationToken?.ThrowIfCancellationRequested();
                            using var pageReader = reader.GetPageReader(pageNumber);
                            var raw = pageReader.GetImage(new NaiveTransparencyRemover());
                            var settings = new MagickReadSettings
                            {
                                Width = (uint)pageReader.GetPageWidth(),
                                Height = (uint)pageReader.GetPageHeight(),
                                Format = MagickFormat.Bgra,
                                Depth = 8
                            };

                            using var image = new MagickImage(raw, settings)
                            {
                                Format = MagickFormat.Png
                            };
                            using var memoryStream = new MemoryStream();
                            image.Write(memoryStream);
                            yield return memoryStream.ToArray();
                        }
                    }

                    yield break;

                case "image/png":
                case "image/jpeg":
                case "image/gif":
                    yield return bytes;
                    yield break;

                default:
                    throw new NotSupportedException($"The document content type '{contentType}' is not supported.");
            }
        }

        private static string ReadWorksheet(IExcelDataReader reader, CancellationToken? cancellationToken)
        {
            StringBuilder csv = new();
            while (reader.Read())
            {
                cancellationToken?.ThrowIfCancellationRequested();

                for (var column = 0; column < reader.FieldCount; column++)
                {
                    if (column > 0)
                    {
                        csv.Append(',');
                    }

                    var value = reader.GetValue(column);
                    if (value is not null)
                    {
                        AppendCsvField(csv, Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
                    }
                }

                csv.Append('\n');
            }

            return csv.ToString();
        }

        private static void AppendCsvField(StringBuilder csv, string value)
        {
            if (!value.Contains(',') && !value.Contains('"') && !value.Contains('\r') && !value.Contains('\n'))
            {
                csv.Append(value);
                return;
            }

            csv.Append('"');
            csv.Append(value.Replace("\"", "\"\"", StringComparison.Ordinal));
            csv.Append('"');
        }
    }
}
