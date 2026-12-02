using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// All-time trader grade; a separate axis from streak_tier. Led by realized profit on sports and esports markets (the money actually banked, about 95 percent of the grade; since 2026-10-22, the sports and esports share of the wallet's realized P&amp;L), with forecasting calibration, risk-adjusted returns, and consistency as the tie-breaker and proven-trader guardrails: any grade above C requires verified net-positive realized profit on those markets, and the top grades also require a real track record of resolved sports and esports markets plus a survivable drawdown. Relative, so it drifts as the cohort moves. Omitted when the trader is Unranked (fewer than 5 markets, or too little verified record to cohort-rank).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Grade0XinsiderComLeaderboardApi>))]
public sealed record Grade0XinsiderComLeaderboardApi : OpenStringEnum<Grade0XinsiderComLeaderboardApi>
{
    private Grade0XinsiderComLeaderboardApi(string value) : base(value)
    {
    }

    public static readonly Grade0XinsiderComLeaderboardApi S = new("S");

    public static readonly Grade0XinsiderComLeaderboardApi A = new("A");

    public static readonly Grade0XinsiderComLeaderboardApi B = new("B");

    public static readonly Grade0XinsiderComLeaderboardApi C = new("C");

    public static readonly Grade0XinsiderComLeaderboardApi D = new("D");

    public static readonly Grade0XinsiderComLeaderboardApi F = new("F");

    public TResult Match<TResult>(Func<TResult> onS,
        Func<TResult> onA,
        Func<TResult> onB,
        Func<TResult> onC,
        Func<TResult> onD,
        Func<TResult> onF,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S => onS(),
            _ when this == A => onA(),
            _ when this == B => onB(),
            _ when this == C => onC(),
            _ when this == D => onD(),
            _ when this == F => onF(),
            _ => otherwise(Value)
        };

    public void Match(Action onS, Action onA, Action onB, Action onC, Action onD, Action onF, Action<string> otherwise)
    {
        if (this == S) onS();
        else if (this == A) onA();
        else if (this == B) onB();
        else if (this == C) onC();
        else if (this == D) onD();
        else if (this == F) onF();
        else otherwise(Value);
    }
}
