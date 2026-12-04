using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// One Polymarket market linked to this game.
/// </summary>
public record GameMarket
{
    /// <summary>
    /// The mkt_-prefixed market id every other V1 response uses.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The raw provider condition id.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always polymarket.
    /// </summary>
    [JsonPropertyName("platform")]
    public string Platform { get; } = "polymarket";

    /// <summary>
    /// The provider's market slug. Omitted when the provider sent none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    /// <summary>
    /// The provider's own market type, for example moneyline or spread. Omitted when the provider sent none. Not an enum: the provider owns this vocabulary and adds to it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sports_market_type")]
    public string? SportsMarketType { get; init; }

    /// <summary>
    /// Which side of the game this market's YES leg pays. Soccer 1X2 legs are explicitly classified as home, draw or away by the provider projection. draw is a real value, not a competitor. Omitted when the provider projection cannot classify the leg, which is not the same as other.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side")]
    public Side0XinsiderComGamesApi? Side { get; init; }

    /// <summary>
    /// The provider's label for the YES outcome. Omitted when the provider sent none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_yes")]
    public string? OutcomeYes { get; init; }

    /// <summary>
    /// The provider's label for the NO outcome. Omitted when the provider sent none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_no")]
    public string? OutcomeNo { get; init; }

    /// <summary>
    /// Polymarket CLOB token ids in the provider's own outcome-index order. Omitted when the provider has published none for this market.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_token_ids")]
    public IReadOnlyList<string>? OutcomeTokenIds { get; init; }

    /// <summary>
    /// Default provider moneyline state. Omitted when this market has no classified moneyline projection; incomplete and invalid projections remain explicit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prices")]
    public GameMarketPricesGameMarket? Prices { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GameMarket? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ConditionId.ValueEquals(other.ConditionId)
            && Platform.ValueEquals(other.Platform)
            && Slug.ValueEquals(other.Slug)
            && SportsMarketType.ValueEquals(other.SportsMarketType)
            && Side.ValueEquals(other.Side)
            && OutcomeYes.ValueEquals(other.OutcomeYes)
            && OutcomeNo.ValueEquals(other.OutcomeNo)
            && OutcomeTokenIds.ValueEquals(other.OutcomeTokenIds)
            && Prices.ValueEquals(other.Prices)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ConditionId);
        hash.AddValue(Platform);
        hash.AddValue(Slug);
        hash.AddValue(SportsMarketType);
        hash.AddValue(Side);
        hash.AddValue(OutcomeYes);
        hash.AddValue(OutcomeNo);
        hash.AddValue(OutcomeTokenIds);
        hash.AddValue(Prices);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
