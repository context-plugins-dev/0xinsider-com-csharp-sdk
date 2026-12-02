using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Window0XinsiderComLeaderboardApi>))]
public sealed record Window0XinsiderComLeaderboardApi : OpenStringEnum<Window0XinsiderComLeaderboardApi>
{
    private Window0XinsiderComLeaderboardApi(string value) : base(value)
    {
    }

    public static readonly Window0XinsiderComLeaderboardApi _7D = new("7d");

    public static readonly Window0XinsiderComLeaderboardApi _30D = new("30d");

    public TResult Match<TResult>(Func<TResult> on_7D, Func<TResult> on_30D, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _7D => on_7D(),
            _ when this == _30D => on_30D(),
            _ => otherwise(Value)
        };

    public void Match(Action on_7D, Action on_30D, Action<string> otherwise)
    {
        if (this == _7D) on_7D();
        else if (this == _30D) on_30D();
        else otherwise(Value);
    }
}
