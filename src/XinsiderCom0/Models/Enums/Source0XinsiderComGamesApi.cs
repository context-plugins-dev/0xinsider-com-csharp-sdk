using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Which board half produced this game.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source0XinsiderComGamesApi>))]
public sealed record Source0XinsiderComGamesApi : OpenStringEnum<Source0XinsiderComGamesApi>
{
    private Source0XinsiderComGamesApi(string value) : base(value)
    {
    }

    public static readonly Source0XinsiderComGamesApi Live = new("live");

    public static readonly Source0XinsiderComGamesApi Upcoming = new("upcoming");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onUpcoming, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Upcoming => onUpcoming(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onUpcoming, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Upcoming) onUpcoming();
        else otherwise(Value);
    }
}
