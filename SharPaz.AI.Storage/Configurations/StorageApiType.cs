using System.ComponentModel;
using System.Globalization;

namespace SharPaz.AI.Storage.Configurations;

[TypeConverter(typeof(StorageApiTypeConverter))]
public sealed record StorageApiType
{
    public static StorageApiType Local { get; } = new("Local");

    public static StorageApiType Custom(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);
        return new StorageApiType(serviceKey);
    }

    public string ServiceKey { get; }

    private StorageApiType(string serviceKey) => ServiceKey = serviceKey;

    public static StorageApiType FromKey(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);

        return serviceKey switch
        {
            var key when string.Equals(key, Local.ServiceKey, StringComparison.OrdinalIgnoreCase) => Local,
            _ => Custom(serviceKey)
        };
    }
}

public sealed class StorageApiTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string serviceKey
            ? StorageApiType.FromKey(serviceKey)
            : base.ConvertFrom(context, culture, value);
}
