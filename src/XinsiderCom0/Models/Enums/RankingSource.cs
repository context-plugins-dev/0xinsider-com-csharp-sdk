using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Ranking evidence provenance for Edge Hunter signals collections. The default board carries this clock/provenance in data.ranking_source and omits this optional meta field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RankingSource>))]
public sealed record RankingSource : OpenStringEnum<RankingSource>
{
    private RankingSource(string value) : base(value)
    {
    }

    public static readonly RankingSource Live = new("live");

    public static readonly RankingSource DbOnly = new("db_only");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onDbOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == DbOnly => onDbOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onDbOnly, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == DbOnly) onDbOnly();
        else otherwise(Value);
    }
}
