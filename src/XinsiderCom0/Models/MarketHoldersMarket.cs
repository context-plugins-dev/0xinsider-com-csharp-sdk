using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record MarketHoldersMarket
{
    /// <summary>
    /// <c>mkt_</c>-prefixed market id.
    /// </summary>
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

    [JsonPropertyName("title")]
    public required string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_slug")]
    public string? EventSlug { get; init; }

    /// <summary>
    /// The canonical category bucket <c>category_win_rate</c> is measured in.
    /// </summary>
    [JsonPropertyName("category")]
    public required string? Category { get; init; }

    [JsonPropertyName("outcome_yes")]
    public required string? OutcomeYes { get; init; }

    [JsonPropertyName("outcome_no")]
    public required string? OutcomeNo { get; init; }

    [JsonPropertyName("token_id_yes")]
    public required string? TokenIdYes { get; init; }

    [JsonPropertyName("token_id_no")]
    public required string? TokenIdNo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("end_date")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// A settled market's roster is whatever the provider still lists as open; it empties as holders redeem.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusMarketHoldersMarket Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
