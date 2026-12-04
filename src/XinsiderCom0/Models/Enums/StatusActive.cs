using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// closed once Polymarket has closed trading or the market has resolved; active otherwise. The same rule labels a market on markets/search, markets/explore and market/{condition_id}/snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusActive>))]
public sealed class StatusActive : OpenStringEnum<StatusActive>
{
    private StatusActive(string value) : base(value)
    {
    }

    public static readonly StatusActive Active = new("active");

    public static readonly StatusActive Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onClosed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
