using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Whether that half returned a truthful source body for this read.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceStatus>))]
public sealed record SourceStatus : OpenStringEnum<SourceStatus>
{
    private SourceStatus(string value) : base(value)
    {
    }

    public static readonly SourceStatus Ok = new("ok");

    public static readonly SourceStatus Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onOk, Func<TResult> onUnavailable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
