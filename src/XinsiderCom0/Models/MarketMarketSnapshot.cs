using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record MarketMarketSnapshot
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("provider")]
    public required string Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonPropertyName("slug")]
    public required string? Slug { get; init; }

    [JsonPropertyName("page_slug")]
    public required string? PageSlug { get; init; }

    [JsonPropertyName("event_slug")]
    public required string? EventSlug { get; init; }

    [JsonPropertyName("category")]
    public required string? Category { get; init; }

    /// <summary>
    /// closed once Polymarket has closed trading or the market has resolved; active otherwise. The same rule labels a market on markets/search, markets/explore and market/{condition_id}/snapshot.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusActive Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    [JsonPropertyName("image")]
    public required string? Image { get; init; }

    /// <summary>
    /// Polymarket series slug from the canonical identity row, null when unavailable. A sports series identifies a league and must not be used as a per-matchup grouping key.
    /// </summary>
    [JsonPropertyName("series_slug")]
    public required string? SeriesSlug { get; init; }

    /// <summary>
    /// Always null. Deprecated (#24169): 0xinsider has never stored a value for this field. The key stays on the wire until its sunset on 2027-02-01 (#29352), when it is removed; do not read it.
    /// </summary>
    [JsonPropertyName("market_type")]
    public required string? MarketType { get; init; }

    /// <summary>
    /// Always null. Deprecated (#24169): 0xinsider stores no value for this field on a Polymarket market. The key stays on the wire until its sunset on 2027-02-01 (#29352), when it is removed; do not read it. market.status and market.resolved_at say whether the market has closed or resolved.
    /// </summary>
    [JsonPropertyName("market_result")]
    public required string? MarketResult { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset? CreatedAt { get; init; }

    [JsonPropertyName("end_date")]
    public required DateTimeOffset? EndDate { get; init; }

    [JsonPropertyName("resolved_at")]
    public required DateTimeOffset? ResolvedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
