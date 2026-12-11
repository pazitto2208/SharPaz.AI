using System.ComponentModel;
using System.Globalization;

namespace SharPaz.AI.Document.Configurations;

[TypeConverter(typeof(AIDocumentApiTypeConverter))]
public sealed record AIDocumentApiType
{
    public static AIDocumentApiType LocalPaddleOCR { get; } = new("LocalPaddleOCR");

    public static AIDocumentApiType Custom(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);
        return new AIDocumentApiType(serviceKey);
    }

    public string ServiceKey { get; }

    private AIDocumentApiType(string serviceKey) => ServiceKey = serviceKey;

    public static AIDocumentApiType FromKey(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);

        return serviceKey switch
        {
            var key when string.Equals(key, LocalPaddleOCR.ServiceKey, StringComparison.OrdinalIgnoreCase) => LocalPaddleOCR,
            _ => Custom(serviceKey)
        };
    }
}

public sealed class AIDocumentApiTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string serviceKey
            ? AIDocumentApiType.FromKey(serviceKey)
            : base.ConvertFrom(context, culture, value);
}
