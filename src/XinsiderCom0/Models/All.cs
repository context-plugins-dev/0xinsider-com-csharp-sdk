using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record All
{
    [JsonPropertyName("current")]
    public required double Current { get; init; }

    [JsonPropertyName("change")]
    public required double Change { get; init; }

    [JsonPropertyName("change_pct")]
    public required double ChangePct { get; init; }

    [JsonPropertyName("best_day")]
    public required double BestDay { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("best_day_date")]
    public DateTimeOffset? BestDayDate { get; init; }

    [JsonPropertyName("worst_day")]
    public required double WorstDay { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("worst_day_date")]
    public DateTimeOffset? WorstDayDate { get; init; }

    [JsonPropertyName("win_days")]
    public required int WinDays { get; init; }

    [JsonPropertyName("loss_days")]
    public required int LossDays { get; init; }

    [JsonPropertyName("avg_day")]
    public required double AvgDay { get; init; }

    [JsonPropertyName("rebase_anchor")]
    public required double RebaseAnchor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
