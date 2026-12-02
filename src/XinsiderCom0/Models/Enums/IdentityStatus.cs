using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdentityStatus>))]
public sealed record IdentityStatus : OpenStringEnum<IdentityStatus>
{
    private IdentityStatus(string value) : base(value)
    {
    }

    public static readonly IdentityStatus Resolved = new("resolved");

    public static readonly IdentityStatus Infrastructure = new("infrastructure");

    public static readonly IdentityStatus Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onResolved,
        Func<TResult> onInfrastructure,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Resolved => onResolved(),
            _ when this == Infrastructure => onInfrastructure(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onResolved, Action onInfrastructure, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Resolved) onResolved();
        else if (this == Infrastructure) onInfrastructure();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
