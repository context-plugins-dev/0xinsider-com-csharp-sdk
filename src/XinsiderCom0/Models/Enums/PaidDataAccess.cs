using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PaidDataAccess>))]
public sealed record PaidDataAccess : OpenStringEnum<PaidDataAccess>
{
    private PaidDataAccess(string value) : base(value)
    {
    }

    public static readonly PaidDataAccess Active = new("active");

    public static readonly PaidDataAccess Lapsed = new("lapsed");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onLapsed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Lapsed => onLapsed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onLapsed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Lapsed) onLapsed();
        else otherwise(Value);
    }
}
