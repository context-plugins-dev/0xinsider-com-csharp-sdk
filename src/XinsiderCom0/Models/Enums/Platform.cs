using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Platform>))]
public sealed record Platform : OpenStringEnum<Platform>
{
    private Platform(string value) : base(value)
    {
    }

    public static readonly Platform Polymarket = new("polymarket");

    public static readonly Platform All = new("all");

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
