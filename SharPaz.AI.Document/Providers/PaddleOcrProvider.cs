using SharPaz.AI.Document.Abstractions;
using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Extensions;
using SharPaz.AI.Document.Models;
using SharPaz.AI.Document.Registries;
using Microsoft.Extensions.Logging;
using OpenCvSharp;
using Sdcb.PaddleOCR;
using Sdcb.PaddleOCR.Models.Local;

namespace SharPaz.AI.Document.Providers;

public class PaddleOcrProvider : IOcrProvider
{
    private readonly ILogger<PaddleOcrProvider> _logger;
    private readonly PaddleOcrRegistry _paddleOcrRegistry;

    public PaddleOcrProvider(ILogger<PaddleOcrProvider> logger, PaddleOcrRegistry paddleOcrRegistry)
    {
        _logger = logger;
        _paddleOcrRegistry = paddleOcrRegistry;
    }

    public async Task<List<DocumentPageModel>> ExtractPlainAsync(Stream stream, AIDocumentConfiguration documentConfiguration, CancellationToken? cancellationToken = default)
    {
        cancellationToken?.ThrowIfCancellationRequested();
        _logger.LogInformation("Starting local PaddleOCR document processing.");

        byte[] documentBytes;
        if (stream is MemoryStream memoryStream
            && memoryStream.TryGetBuffer(out var buffer)
            && buffer.Offset == 0
            && buffer.Count == buffer.Array!.Length)
        {
            documentBytes = buffer.Array;
        }
        else
        {
            documentBytes = await stream.ToBytesAsync(cancellationToken ?? CancellationToken.None).ConfigureAwait(false);
        }

        List<DocumentPageModel> pages = [];
        var pageImages = documentBytes.EnumeratePaginatedBytesImages(cancellationToken: cancellationToken ?? CancellationToken.None);
        foreach (var pageImage in pageImages)
        {
            AddRecognizedPage(pageImage, pages, cancellationToken);
        }

        _logger.LogInformation("Completed local PaddleOCR processing for {PageCount} pages.", pages.Count);
        return pages;
    }

    private void AddRecognizedPage(byte[] imageBytes, List<DocumentPageModel> pages, CancellationToken? cancellationToken)
    {
        cancellationToken?.ThrowIfCancellationRequested();
        _logger.LogInformation("Processing page {PageNumber} with PaddleOCR.", pages.Count + 1);
        PaddleOcrAll ocr = _paddleOcrRegistry.GetModel(LocalFullModels.LatinV5);
        using Mat image = Cv2.ImDecode(imageBytes, ImreadModes.Color);
        PaddleOcrResult result;
        lock (ocr)
        {
            result = ocr.Run(image);
        }

        pages.Add(new DocumentPageModel
        {
            PageNumber = pages.Count + 1,
            Text = result.Text,
        });
        _logger.LogInformation("Completed processing page {PageNumber} with PaddleOCR.", pages.Count);
    }
}
