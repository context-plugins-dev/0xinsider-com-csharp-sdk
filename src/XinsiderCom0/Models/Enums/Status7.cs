using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status7>))]
public sealed record Status7 : OpenStringEnum<Status7>
{
    private Status7(string value) : base(value)
    {
    }

    public static readonly Status7 ProviderBacked = new("provider_backed");

    public static readonly Status7 DbMirror = new("db_mirror");

    public static readonly Status7 Computed = new("computed");

    public static readonly Status7 Partial = new("partial");

    public static readonly Status7 NotApplicable = new("not_applicable");

    public static readonly Status7 Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onProviderBacked,
        Func<TResult> onDbMirror,
        Func<TResult> onComputed,
        Func<TResult> onPartial,
        Func<TResult> onNotApplicable,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProviderBacked => onProviderBacked(),
            _ when this == DbMirror => onDbMirror(),
            _ when this == Computed => onComputed(),
            _ when this == Partial => onPartial(),
            _ when this == NotApplicable => onNotApplicable(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onProviderBacked,
        Action onDbMirror,
        Action onComputed,
        Action onPartial,
        Action onNotApplicable,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == ProviderBacked) onProviderBacked();
        else if (this == DbMirror) onDbMirror();
        else if (this == Computed) onComputed();
        else if (this == Partial) onPartial();
        else if (this == NotApplicable) onNotApplicable();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
