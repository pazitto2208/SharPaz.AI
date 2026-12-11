using System.ComponentModel;
using System.Globalization;

namespace SharPaz.AI.Search.Configurations;

[TypeConverter(typeof(AISearchApiTypeConverter))]
public sealed record AISearchApiType
{
    public static AISearchApiType LocalLiteDBSearch { get; } = new("LocalLiteDBSearch");

    public static AISearchApiType Custom(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);
        return new AISearchApiType(serviceKey);
    }

    public string ServiceKey { get; }

    private AISearchApiType(string serviceKey) => ServiceKey = serviceKey;

    public static AISearchApiType FromKey(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);

        return serviceKey switch
        {
            var key when string.Equals(key, LocalLiteDBSearch.ServiceKey, StringComparison.OrdinalIgnoreCase) => LocalLiteDBSearch,
            _ => Custom(serviceKey)
        };
    }
}

public sealed class AISearchApiTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string serviceKey
            ? AISearchApiType.FromKey(serviceKey)
            : base.ConvertFrom(context, culture, value);
}
