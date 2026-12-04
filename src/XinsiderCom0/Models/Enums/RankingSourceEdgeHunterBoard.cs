using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// live uses the current graded holder pile; db_only is a weaker stored-data fallback.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RankingSourceEdgeHunterBoard>))]
public sealed class RankingSourceEdgeHunterBoard : OpenStringEnum<RankingSourceEdgeHunterBoard>
{
    private RankingSourceEdgeHunterBoard(string value) : base(value)
    {
    }

    public static readonly RankingSourceEdgeHunterBoard Live = new("live");

    public static readonly RankingSourceEdgeHunterBoard DbOnly = new("db_only");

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
