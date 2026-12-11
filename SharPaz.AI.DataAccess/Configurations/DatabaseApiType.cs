using System.ComponentModel;
using System.Globalization;

namespace SharPaz.AI.DataAccess.Configurations;

[TypeConverter(typeof(DatabaseApiTypeConverter))]
public sealed record DatabaseApiType
{
    public static DatabaseApiType LocalLiteDB { get; } = new("LocalLiteDB");

    public static DatabaseApiType Custom(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);
        return new DatabaseApiType(serviceKey);
    }

    public string ServiceKey { get; }

    private DatabaseApiType(string serviceKey) => ServiceKey = serviceKey;

    public static DatabaseApiType FromKey(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);

        return serviceKey switch
        {
            var key when string.Equals(key, LocalLiteDB.ServiceKey, StringComparison.OrdinalIgnoreCase) => LocalLiteDB,
            _ => Custom(serviceKey)
        };
    }
}

public sealed class DatabaseApiTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string serviceKey
            ? DatabaseApiType.FromKey(serviceKey)
            : base.ConvertFrom(context, culture, value);
}
