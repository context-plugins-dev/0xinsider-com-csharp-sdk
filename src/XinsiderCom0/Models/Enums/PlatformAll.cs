using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PlatformAll>))]
public sealed class PlatformAll : OpenStringEnum<PlatformAll>
{
    private PlatformAll(string value) : base(value)
    {
    }

    public static readonly PlatformAll Polymarket = new("polymarket");

    public static readonly PlatformAll All = new("all");

    public TResult Match<TResult>(Func<TResult> onPolymarket, Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Polymarket => onPolymarket(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onPolymarket, Action onAll, Action<string> otherwise)
    {
        if (this == Polymarket) onPolymarket();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
