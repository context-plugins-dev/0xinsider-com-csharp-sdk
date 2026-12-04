using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record Trader0XinsiderComTradersApi
{
    /// <summary>
    /// Prefixed ID (trd_...).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("address")]
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grade")]
    public Grade? Grade { get; init; }

    /// <summary>
    /// Hot-streak tier (trailing-7d cross-sectional percentile); a separate axis from the all-time grade. Omitted when there is no recent activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streak_tier")]
    public StreakTierLeaderboardEntry? StreakTier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("score")]
    public double? Score { get; init; }

    /// <summary>
    /// Optional forecast score on the documented display scale. Null when unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forecast_score")]
    public double? ForecastScore { get; init; }

    /// <summary>
    /// Optional measured forecast context. Missing values remain unavailable rather than being inferred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forecast_evidence")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? ForecastEvidence { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rank")]
    public int? Rank { get; init; }

    [JsonPropertyName("pnl")]
    public required Pnl Pnl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sports and esports markets only since 2026-10-27 (#29830): markets_traded and win_rate come from the wallet's sports and esports record (pnl.in_scope), and total_volume from its stored trade days. A wallet that traded no sports or esports market never gets a record: markets_traded is 0 and win_rate is omitted (since 2026-10-29, #30589, #30657). A wallet that trades only combos has no record either: both are omitted (since 2026-10-29, #30637).
    /// </summary>
    [JsonPropertyName("stats")]
    public required Stats Stats
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategy")]
    public Strategy0XinsiderComTradersApi? Strategy { get; init; }

    /// <summary>
    /// Per-category rank context when expand=categories is requested. Values include available rank, category totals, performance and record counts; scaled_total_pnl is a legacy alias of total_pnl. Its measurement basis and update timing differ from the plain record returned by GET /api/v1/trader/{address}/categories, so the two need not agree. Use this for rank context and that route for the plain record. Sports and esports only (#28761): keys are sports and esports categories, and a category outside them is omitted, as on that route. The inner key-set is intentionally unconstrained and may contain additional compatibility fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_strengths")]
    public IReadOnlyDictionary<string, JsonElement>? CategoryStrengths
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Deprecated since 2026-10-27 and never sent. These advanced risk and performance metrics covered every Polymarket market of the wallet, and wallet figures cover sports and esports markets only (#29589). expand=quant_metrics is still accepted and adds nothing. For the sports and esports record read pnl.in_scope here, and GET /api/v1/trader/{address}/pnl for its daily series. The member shape below is what the object held before; it is kept so existing type declarations still compile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quant_metrics")]
    public QuantMetrics? QuantMetrics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_active")]
    public DateTimeOffset? LastActive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("synced_at")]
    public DateTimeOffset? SyncedAt { get; init; }

    /// <summary>
    /// synced, unknown, or pending.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sync_status")]
    public string? SyncStatus { get; init; }

    /// <summary>
    /// Data age and coverage for this trader body. Always present. Its six groups are sync (traders.last_synced, covering last_active, synced_at and sync_status), sports_record (trader_product_scope_records.computed_at, covering pnl.in_scope, stats.markets_traded and stats.win_rate: unavailable until the wallet's sports and esports record is computed, partial while it has no decided sports or esports market; for a wallet that traded no sports or esports market, which never gets a record, partial with owner traders.last_synced, as of the completed sync that found none, stats.markets_traded 0 and pnl.in_scope and stats.win_rate omitted, since 2026-10-29, #30589, #30657; for a wallet that trades only combos and holds no single sports or esports market, partial with owner traders.last_synced and all three omitted, since 2026-10-29, #30637), ranking (trader_rankings.computed_at, covering grade, score, streak_tier, forecast_score and forecast_evidence), leaderboard_rank (leaderboard_rank_refresh_state.completed_at, the completion time of the latest fully completed global rank refresh, covering rank), volume (traders.last_synced, covering stats.total_volume, the sum of the trade days the sync stores: unavailable before the first completed sync and while a stored day's sports and esports volume is not computed) and positions (trader_position_snapshots.last_refreshed_at with traders.last_synced as fallback, covering pnl.unrealized, the open-position aggregate). Since 2026-10-27 (#29830) there is no leaderboard_pnl group, and volume is dated by the sync clock instead of trader_usd_volume.observed_at. The positions clock is the latest successful /positions snapshot when one exists, otherwise the last completed trader sync. A rank or position value remains unknown or unavailable when its clock or value is absent. For an unknown wallet every group is unavailable. If the open-position read itself fails, positions is unavailable with a reason that says so, pnl.unrealized is absent, and the body is answered fresh (meta.cached false) and is not kept for later callers.
    /// </summary>
    [JsonPropertyName("data_quality")]
    public required DataQualityTrader DataQuality
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Field-level trust metadata. Present only when expand=trust or expand[]=trust is requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trust")]
    public TraderTrustTrader? Trust { get; init; }

    /// <summary>
    /// Current evidence for observed and known categories (expand=categories or expand[]=categories). Omitted unless expanded. Includes insufficient, stale, unknown and degraded rows; absence of a category is not proof of skill. The global grade is unchanged. Sports and esports only (#28827): a category outside them is omitted, as on GET /api/v1/trader/{address}/categories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_records")]
    public IReadOnlyList<CategorySkillV2>? CategoryRecords { get; init; }

    /// <summary>
    /// Model-wide readiness, read in the same database snapshot as category_records. Individual category rows retain their own status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category_skill_model")]
    public CategorySkillModelReadiness? CategorySkillModel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Trader0XinsiderComTradersApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Address.ValueEquals(other.Address)
            && Username.ValueEquals(other.Username)
            && Grade.ValueEquals(other.Grade)
            && StreakTier.ValueEquals(other.StreakTier)
            && Score.ValueEquals(other.Score)
            && ForecastScore.ValueEquals(other.ForecastScore)
            && ForecastEvidence.ValueEquals(other.ForecastEvidence)
            && Rank.ValueEquals(other.Rank)
            && Pnl.ValueEquals(other.Pnl)
            && Stats.ValueEquals(other.Stats)
            && Strategy.ValueEquals(other.Strategy)
            && CategoryStrengths.ValueEquals(other.CategoryStrengths)
            && QuantMetrics.ValueEquals(other.QuantMetrics)
            && LastActive.ValueEquals(other.LastActive)
            && SyncedAt.ValueEquals(other.SyncedAt)
            && SyncStatus.ValueEquals(other.SyncStatus)
            && DataQuality.ValueEquals(other.DataQuality)
            && Trust.ValueEquals(other.Trust)
            && CategoryRecords.ValueEquals(other.CategoryRecords)
            && CategorySkillModel.ValueEquals(other.CategorySkillModel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Address);
        hash.AddValue(Username);
        hash.AddValue(Grade);
        hash.AddValue(StreakTier);
        hash.AddValue(Score);
        hash.AddValue(ForecastScore);
        hash.AddValue(ForecastEvidence);
        hash.AddValue(Rank);
        hash.AddValue(Pnl);
        hash.AddValue(Stats);
        hash.AddValue(Strategy);
        hash.AddValue(CategoryStrengths);
        hash.AddValue(QuantMetrics);
        hash.AddValue(LastActive);
        hash.AddValue(SyncedAt);
        hash.AddValue(SyncStatus);
        hash.AddValue(DataQuality);
        hash.AddValue(Trust);
        hash.AddValue(CategoryRecords);
        hash.AddValue(CategorySkillModel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
