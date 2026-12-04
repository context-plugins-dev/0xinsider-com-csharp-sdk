using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// final only for a body whose source read started at or after final_after (the UTC close of the range plus the whale-trade ingestion budget). rolling for a live range and for a closed range still inside that budget: such a body refreshes every five minutes, is rebuilt once after final_after, and is then frozen. Before 2026-09-22 a closed range read final from the calendar alone, even for a body built before the range ended (#16225).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSnapshotState>))]
public sealed class StatusSnapshotState : OpenStringEnum<StatusSnapshotState>
{
    private StatusSnapshotState(string value) : base(value)
    {
    }

    public static readonly StatusSnapshotState Final = new("final");

    public static readonly StatusSnapshotState Rolling = new("rolling");

    public TResult Match<TResult>(Func<TResult> onFinal, Func<TResult> onRolling, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Final => onFinal(),
            _ when this == Rolling => onRolling(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinal, Action onRolling, Action<string> otherwise)
    {
        if (this == Final) onFinal();
        else if (this == Rolling) onRolling();
        else otherwise(Value);
    }
}
