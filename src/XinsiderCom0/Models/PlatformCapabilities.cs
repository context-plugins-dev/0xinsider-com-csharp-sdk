using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record PlatformCapabilities
{
    /// <summary>
    /// Every capability the API serves reports supported. The field names a per-capability status so a client can branch on coverage; no other value is emitted.
    /// </summary>
    [JsonPropertyName("grade")]
    public string Grade { get; } = "supported";

    /// <summary>
    /// Every capability the API serves reports supported. The field names a per-capability status so a client can branch on coverage; no other value is emitted.
    /// </summary>
    [JsonPropertyName("pnl")]
    public string Pnl { get; } = "supported";

    /// <summary>
    /// Every capability the API serves reports supported. The field names a per-capability status so a client can branch on coverage; no other value is emitted.
    /// </summary>
    [JsonPropertyName("strategy")]
    public string Strategy { get; } = "supported";

    /// <summary>
    /// Every capability the API serves reports supported. The field names a per-capability status so a client can branch on coverage; no other value is emitted.
    /// </summary>
    [JsonPropertyName("timeline")]
    public string Timeline { get; } = "supported";

    /// <summary>
    /// The large-trade feed. Canonical key since #16304; whale_signal is its deprecated spelling, emitted beside it with the same value until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("large_trades")]
    public string LargeTrades { get; } = "supported";

    /// <summary>
    /// Deprecated spelling of large_trades, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read large_trades.
    /// </summary>
    [JsonPropertyName("whale_signal")]
    public string WhaleSignal { get; } = "supported";

    /// <summary>
    /// Every capability the API serves reports supported. The field names a per-capability status so a client can branch on coverage; no other value is emitted.
    /// </summary>
    [JsonPropertyName("suspicious_trades")]
    public string SuspiciousTrades { get; } = "supported";

    /// <summary>
    /// Deprecated spelling of suspicious_trades, emitted beside it with the same value. Sunset 2027-02-01 (#29352): removed from V1 on that date; read suspicious_trades.
    /// </summary>
    [JsonPropertyName("insider_radar")]
    public string InsiderRadar { get; } = "supported";

    /// <summary>
    /// Every capability the API serves reports supported. The field names a per-capability status so a client can branch on coverage; no other value is emitted.
    /// </summary>
    [JsonPropertyName("market_snapshot")]
    public string MarketSnapshot { get; } = "supported";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
