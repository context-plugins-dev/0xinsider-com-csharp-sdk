using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record SnapshotCompleteness
{
    /// <summary>
    /// complete only on a final body (snapshot.status final). partial for a live range and for a closed range whose body was read before final_after; reason says which. empty when the range has no whale activity.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status0XinsiderComReportsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reason")]
    public required string Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("expected_days")]
    public required int ExpectedDays { get; init; }

    /// <summary>
    /// Canonical key since #16304; covered_days_with_whale_activity is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("covered_days_with_large_trade_activity")]
    public required int CoveredDaysWithLargeTradeActivity { get; init; }

    /// <summary>
    /// Deprecated spelling of covered_days_with_large_trade_activity, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read covered_days_with_large_trade_activity.
    /// </summary>
    [JsonPropertyName("covered_days_with_whale_activity")]
    public required int CoveredDaysWithWhaleActivity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
