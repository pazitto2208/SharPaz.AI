using System.ComponentModel;
using System.Globalization;

namespace SharPaz.AI.Agents.Models.AIAgent;

[TypeConverter(typeof(AIAgentApiTypeConverter))]
public sealed record AIAgentApiType
{
    public static AIAgentApiType Llamasharp { get; } = new("Llamasharp");
    public static AIAgentApiType OpenAI { get; } = new("OpenAI");
    public static AIAgentApiType MicrosoftFoundry { get; } = new("MicrosoftFoundry");
    public static AIAgentApiType GoogleGemini { get; } = new("GoogleGemini");

    public static AIAgentApiType Custom(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);
        return new AIAgentApiType(serviceKey);
    }

    public string ServiceKey { get; }

    private AIAgentApiType(string serviceKey) => ServiceKey = serviceKey;

    public static AIAgentApiType FromKey(string serviceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);

        return serviceKey switch
        {
            var key when string.Equals(key, Llamasharp.ServiceKey, StringComparison.OrdinalIgnoreCase) => Llamasharp,
            var key when string.Equals(key, OpenAI.ServiceKey, StringComparison.OrdinalIgnoreCase) => OpenAI,
            var key when string.Equals(key, MicrosoftFoundry.ServiceKey, StringComparison.OrdinalIgnoreCase) => MicrosoftFoundry,
            var key when string.Equals(key, GoogleGemini.ServiceKey, StringComparison.OrdinalIgnoreCase) => GoogleGemini,
            _ => Custom(serviceKey)
        };
    }
}

public sealed class AIAgentApiTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string serviceKey
            ? AIAgentApiType.FromKey(serviceKey)
            : base.ConvertFrom(context, culture, value);
}
