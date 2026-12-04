using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

/// <summary>
/// Recorded lead wallet facts on a full response when available. Position and category history are frozen at publication; they are not live balances or pick win probabilities.
/// </summary>
public record PickLeadBacker
{
    /// <summary>
    /// Lead trader wallet address.
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Recorded provider display name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>
    /// Trader grade recorded at publication.
    /// </summary>
    [JsonPropertyName("grade")]
    public required string Grade
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Canonical sport of the recorded directional history.
    /// </summary>
    [JsonPropertyName("category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider-reported position value on the backed outcome at publication, in USD. It is the gross value on that outcome and does not subtract shares the wallet held on the other outcome; see net_position_usd. It is not the entry cost or a live balance.
    /// </summary>
    [JsonPropertyName("position_usd")]
    public required double PositionUsd { get; init; }

    /// <summary>
    /// Net value of the lead's position toward the backed outcome at publication, in USD: shares held on the backed outcome minus shares held on the other outcome of the same market, valued at the backed outcome's provider price at publication. Present only when the wallet also held the other outcome; absent for a one-sided position, whose net equals position_usd. It is not a live balance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("net_position_usd")]
    public double? NetPositionUsd { get; init; }

    /// <summary>
    /// Start time of the provider position fetch used at publication. This conservative observation clock precedes completion; the position is not a live balance.
    /// </summary>
    [JsonPropertyName("position_observed_at")]
    public required DateTimeOffset PositionObservedAt { get; init; }

    /// <summary>
    /// Distinct directional events in the recorded category history.
    /// </summary>
    [JsonPropertyName("directional_event_count")]
    public required int DirectionalEventCount { get; init; }

    /// <summary>
    /// Events with strictly positive native terminal P&amp;L in the same frozen category sample as directional_event_count, realized_pnl_usd and roi. Multiple market positions in one event contribute one combined event result. Zero-profit events remain in directional_event_count but do not increase this count. This is a recorded wallet result, not a market win rate or the pick's win probability.
    /// </summary>
    [JsonPropertyName("profitable_event_count")]
    [Minimum(0)]
    [Maximum(2147483647)]
    public required int ProfitableEventCount { get; init; }

    /// <summary>
    /// Realized P&amp;L over the recorded directional category sample, in USD. Excludes open positions and later changes.
    /// </summary>
    [JsonPropertyName("realized_pnl_usd")]
    public required double RealizedPnlUsd { get; init; }

    /// <summary>
    /// Recorded entry basis of that directional sample, in USD; not a claim of complete trading costs or fees.
    /// </summary>
    [JsonPropertyName("entry_basis_usd")]
    public required double EntryBasisUsd { get; init; }

    /// <summary>
    /// Realized P&amp;L divided by recorded entry basis, as a fraction: 0.10 means 10%. This is a wallet statistic, not a pick win probability.
    /// </summary>
    [JsonPropertyName("roi")]
    public required double Roi { get; init; }

    /// <summary>
    /// Peak-to-trough realized P&amp;L drawdown after each event result in the recorded sample, in USD. Excludes intragame, unrealized, and account equity drawdown.
    /// </summary>
    [JsonPropertyName("max_realized_drawdown_usd")]
    public required double MaxRealizedDrawdownUsd { get; init; }

    /// <summary>
    /// Timestamp when the directional history evidence was recorded, separate from the provider position snapshot clock.
    /// </summary>
    [JsonPropertyName("recorded_at")]
    public required DateTimeOffset RecordedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
