using Sdcb.PaddleInference;
using Sdcb.PaddleOCR;
using Sdcb.PaddleOCR.Models;

namespace SharPaz.AI.Document.Registries;

public sealed class PaddleOcrRegistry : IDisposable
{
    private readonly object _syncRoot = new();
    private readonly Dictionary<FullOcrModel, PaddleOcrAll> _models = new(ReferenceEqualityComparer.Instance);
    private bool _disposed;

    public PaddleOcrAll GetModel(FullOcrModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        lock (_syncRoot)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_models.TryGetValue(model, out var ocr))
            {
                return ocr;
            }

            ocr = new PaddleOcrAll(model, PaddleDevice.Mkldnn())
            {
                AllowRotateDetection = false,
                Enable180Classification = false,
            };

            _models.Add(model, ocr);
            return ocr;
        }
    }

    public void Dispose()
    {
        lock (_syncRoot)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            List<Exception>? disposalExceptions = null;
            foreach (var ocr in _models.Values)
            {
                try
                {
                    ocr.Dispose();
                }
                catch (Exception exception)
                {
                    (disposalExceptions ??= []).Add(exception);
                }
            }

            _models.Clear();

            if (disposalExceptions is not null)
            {
                throw new AggregateException("One or more PaddleOCR engines could not be disposed.", disposalExceptions);
            }
        }
    }
}