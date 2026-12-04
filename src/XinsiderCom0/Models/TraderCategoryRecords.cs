using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record TraderCategoryRecords
{
    /// <summary>
    /// Prefixed trader id (trd_&lt;wallet&gt;).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Resolved wallet address, lowercased.
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Which sample the counts come from: every settled market in the category, at any position size. category_strengths on the trader endpoint reads the floored calibration sample instead, so the two differ in both directions: measured on production 2026-09-22 over the 122,497 wallet-category pairs with at least 20 decided markets on both bases, the floored rate was higher in 56.5% of pairs and lower in 34.5%, median +0.6 points, p10 -4.6, p90 +9.8, with 14.0% of pairs 10 points apart or more. Neither corrects the other.
    /// </summary>
    [JsonPropertyName("basis")]
    public string Basis { get; } = "settled_markets_all_sizes";

    /// <summary>
    /// Decided markets a category needs before win_rate is served. Published so a caller can apply its own sample rule to the raw counts.
    /// </summary>
    [JsonPropertyName("min_decided_for_win_rate")]
    public required int MinDecidedForWinRate { get; init; }

    /// <summary>
    /// When the served records were last rebuilt (RFC3339, Z): the newest stamp among every row served, game rows included, which the daily rebuild writes in one transaction. Null when the wallet has no record at all.
    /// </summary>
    [JsonPropertyName("computed_at")]
    public required DateTimeOffset? ComputedAt { get; init; }

    /// <summary>
    /// One entry per canonical category with at least one decided market, ordered by decided descending then category. A category with no decided market is omitted. The Esports entry carries its per-game records in games.
    /// </summary>
    [JsonPropertyName("records")]
    public required IReadOnlyList<TraderCategoryRecord> Records
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TraderCategoryRecords? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Address.ValueEquals(other.Address)
            && Basis.ValueEquals(other.Basis)
            && MinDecidedForWinRate.ValueEquals(other.MinDecidedForWinRate)
            && ComputedAt.ValueEquals(other.ComputedAt)
            && Records.ValueEquals(other.Records)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Address);
        hash.AddValue(Basis);
        hash.AddValue(MinDecidedForWinRate);
        hash.AddValue(ComputedAt);
        hash.AddValue(Records);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
