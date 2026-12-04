using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>sharp_money_flow_detected</c> data (Pro and Max): ranked-trader net flow on a market crossed the threshold. The deprecated spelling <c>smart_money_flow_detected</c> delivers the same object until its sunset on 2027-02-01 (#29352).
/// </summary>
public record SharpMoneyFlowDetectedData
{
    /// <summary>
    /// Polymarket condition id of the market.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Signed ranked-trader net flow in USD over <c>window</c>: positive is net into YES, negative net into NO.
    /// </summary>
    [JsonPropertyName("net_flow_usd")]
    public required double NetFlowUsd { get; init; }

    /// <summary>
    /// Absolute value of <c>net_flow_usd</c>, the magnitude compared with the threshold.
    /// </summary>
    [JsonPropertyName("abs_net_flow_usd")]
    public required double AbsNetFlowUsd { get; init; }

    /// <summary>
    /// <c>yes</c> when <c>net_flow_usd</c> is 0 or more, else <c>no</c>.
    /// </summary>
    [JsonPropertyName("dominant_side")]
    public required DominantSide DominantSide
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Minimum trader grade included in the flow.
    /// </summary>
    [JsonPropertyName("grade_floor")]
    public required GradeFloor GradeFloor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Ranked-trader large fills that make up the flow.
    /// </summary>
    [JsonPropertyName("whale_trade_count")]
    public required int WhaleTradeCount { get; init; }

    /// <summary>
    /// Window the flow was aggregated over, for example <c>24h</c>.
    /// </summary>
    [JsonPropertyName("window")]
    public required string Window
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
