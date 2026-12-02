using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// <c>upgrade</c> when <c>new_grade</c> is better than <c>old_grade</c>, else <c>downgrade</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Direction0XinsiderComWebhooksApi>))]
public sealed record Direction0XinsiderComWebhooksApi : OpenStringEnum<Direction0XinsiderComWebhooksApi>
{
    private Direction0XinsiderComWebhooksApi(string value) : base(value)
    {
    }

    public static readonly Direction0XinsiderComWebhooksApi Upgrade = new("upgrade");

    public static readonly Direction0XinsiderComWebhooksApi Downgrade = new("downgrade");

    public TResult Match<TResult>(Func<TResult> onUpgrade,
        Func<TResult> onDowngrade,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Upgrade => onUpgrade(),
            _ when this == Downgrade => onDowngrade(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpgrade, Action onDowngrade, Action<string> otherwise)
    {
        if (this == Upgrade) onUpgrade();
        else if (this == Downgrade) onDowngrade();
        else otherwise(Value);
    }
}
