using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusTrustReconciliation>))]
public sealed class StatusTrustReconciliation : OpenStringEnum<StatusTrustReconciliation>
{
    private StatusTrustReconciliation(string value) : base(value)
    {
    }

    public static readonly StatusTrustReconciliation ProviderBacked = new("provider_backed");

    public static readonly StatusTrustReconciliation DbMirror = new("db_mirror");

    public static readonly StatusTrustReconciliation Computed = new("computed");

    public static readonly StatusTrustReconciliation Partial = new("partial");

    public static readonly StatusTrustReconciliation NotApplicable = new("not_applicable");

    public static readonly StatusTrustReconciliation Unavailable = new("unavailable");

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
