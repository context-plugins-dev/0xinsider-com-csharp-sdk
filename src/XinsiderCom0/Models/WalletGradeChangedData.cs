using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>wallet_grade_changed</c> data (Pro and Max): a tracked wallet's grade moved on a re-grade.
/// </summary>
public record WalletGradeChangedData
{
    /// <summary>
    /// Lowercased proxy wallet address.
    /// </summary>
    [JsonPropertyName("wallet")]
    public required string Wallet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 0xinsider's numeric id for the wallet.
    /// </summary>
    [JsonPropertyName("trader_id")]
    public required int TraderId { get; init; }

    /// <summary>
    /// The grade before the move. Never equal to <c>new_grade</c>.
    /// </summary>
    [JsonPropertyName("old_grade")]
    public required OldGrade OldGrade
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("new_grade")]
    public required NewGrade NewGrade
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>upgrade</c> when <c>new_grade</c> is better than <c>old_grade</c>, else <c>downgrade</c>.
    /// </summary>
    [JsonPropertyName("direction")]
    public required Direction0XinsiderComWebhooksApi Direction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Cohort skill index that drove the grade, 0 to 1.
    /// </summary>
    [JsonPropertyName("skill_index")]
    public required double SkillIndex { get; init; }

    /// <summary>
    /// Final 0 to 100 score banded into the new grade.
    /// </summary>
    [JsonPropertyName("final_score")]
    public required double FinalScore { get; init; }

    /// <summary>
    /// The ranking date of the re-grade.
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
