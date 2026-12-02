using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Every capability the API serves reports supported. The field names a per-capability status so a client can branch on coverage; no other value is emitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlatformCapabilityStatus>))]
public sealed record PlatformCapabilityStatus : OpenStringEnum<PlatformCapabilityStatus>
{
    private PlatformCapabilityStatus(string value) : base(value)
    {
    }

    public static readonly PlatformCapabilityStatus Supported = new("supported");

    public TResult Match<TResult>(Func<TResult> onSupported, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Supported => onSupported(),
            _ => otherwise(Value)
        };

    public void Match(Action onSupported, Action<string> otherwise)
    {
        if (this == Supported) onSupported();
        else otherwise(Value);
    }
}
