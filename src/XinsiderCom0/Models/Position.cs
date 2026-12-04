using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record Position
{
    /// <summary>
    /// Composite prefixed ID <c>pos_&lt;wallet&gt;:&lt;condition_id&gt;:&lt;outcome_index&gt;</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Provider discriminator. Polymarket only.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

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
    /// Binary outcome side. Non-binary positions are not surfaced on V1.
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XinsiderComPositionsApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Polymarket CLOB token id (ERC1155 asset id, decimal string) for this outcome; null when unavailable (e.g. unsynced markets).
    /// </summary>
    [JsonPropertyName("token_id")]
    public required string? TokenId { get; init; }

    /// <summary>
    /// Live share count from the wallet_positions mirror.
    /// </summary>
    [JsonPropertyName("shares")]
    public required double Shares { get; init; }

    /// <summary>
    /// Volume-weighted entry price for this leg.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_price")]
    public double? AvgPrice { get; init; }

    /// <summary>
    /// Current mark-to-market value in USD (always non-null on V1 — pre-reconcile rows are excluded).
    /// </summary>
    [JsonPropertyName("current_value_usd")]
    public required double CurrentValueUsd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initial_value_usd")]
    public double? InitialValueUsd { get; init; }

    /// <summary>
    /// Unrealized P&amp;L for the open position (Polymarket <c>cashPnl</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cash_pnl")]
    public double? CashPnl { get; init; }

    /// <summary>
    /// Closed-leg P&amp;L rolled up (Polymarket <c>realizedPnl</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realized_pnl")]
    public double? RealizedPnl { get; init; }

    /// <summary>
    /// Additive lossless source atoms for the display-safe position fields. Parse every <c>value</c> with decimal-safe arithmetic; never recover exact values from the numeric twins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exact")]
    public PositionExactPosition? Exact { get; init; }

    /// <summary>
    /// Max updated_at across mirror legs for this pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_reconciled_at")]
    public DateTimeOffset? LastReconciledAt { get; init; }

    /// <summary>
    /// Backend-computed staleness bucket derived from last_reconciled_at.
    /// </summary>
    [JsonPropertyName("freshness")]
    public required Freshness0XinsiderComPositionsApi Freshness
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("trader")]
    public required Trader0XinsiderComPositionsApi Trader
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("market")]
    public required Market0XinsiderComPositionsApi Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
