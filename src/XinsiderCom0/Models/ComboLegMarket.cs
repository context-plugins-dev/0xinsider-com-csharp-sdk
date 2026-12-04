using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboLegMarket
{
    /// <summary>
    /// Source of the leg facts.
    /// </summary>
    [JsonPropertyName("source")]
    public required Source Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Full binary CTF condition ID for this leg.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonPropertyName("slug")]
    public required string? Slug { get; init; }

    [JsonPropertyName("event_slug")]
    public required string? EventSlug { get; init; }

    /// <summary>
    /// Provider-resolved URL including the referral tag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("polymarket_url")]
    [Format(FormatKind.Uri)]
    public string? PolymarketUrl { get; init; }

    [JsonPropertyName("outcome_label")]
    public required string? OutcomeLabel { get; init; }

    [JsonPropertyName("image")]
    public required string? Image { get; init; }

    [JsonPropertyName("category")]
    public required string? Category { get; init; }

    /// <summary>
    /// Provider outcome index; negative sentinels describe void or unresolved states.
    /// </summary>
    [JsonPropertyName("winning_outcome")]
    public required long? WinningOutcome { get; init; }

    [JsonPropertyName("resolved_at")]
    public required DateTimeOffset? ResolvedAt { get; init; }

    /// <summary>
    /// A closed market may still have no terminal outcome.
    /// </summary>
    [JsonPropertyName("market_closed")]
    public required bool? MarketClosed { get; init; }

    /// <summary>
    /// Stored daily price for this leg outcome token; not a live quote.
    /// </summary>
    [JsonPropertyName("pick_price_daily")]
    public required double? PickPriceDaily { get; init; }

    /// <summary>
    /// Observation time of the stored daily price.
    /// </summary>
    [JsonPropertyName("pick_price_as_of")]
    public required DateTimeOffset? PickPriceAsOf { get; init; }

    /// <summary>
    /// Whole days since the stored daily bucket.
    /// </summary>
    [JsonPropertyName("pick_price_age_days")]
    public required long? PickPriceAgeDays { get; init; }

    /// <summary>
    /// Unmodified provider leg status when available.
    /// </summary>
    [JsonPropertyName("provider_leg_status")]
    public required string? ProviderLegStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
