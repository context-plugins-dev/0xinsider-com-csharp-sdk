using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record CounterpartyParticipant
{
    [JsonPropertyName("counterparty_key")]
    public required string CounterpartyKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lowercase Polygon wallet from the exact OrderFilled log.
    /// </summary>
    [JsonPropertyName("execution_wallet")]
    public required string ExecutionWallet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("identity_status")]
    public required IdentityStatus IdentityStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolved_user_id")]
    public string? ResolvedUserId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wallet_family")]
    public string? WalletFamily { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolution_block")]
    public int? ResolutionBlock { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolution_source")]
    public string? ResolutionSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("display_name")]
    public string? DisplayName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grade")]
    public string? Grade { get; init; }

    /// <summary>
    /// Latest nonfuture recorded wallet-wide trade time for the tracked trader supplying this participant's grade. Omitted when unavailable; not the receipt time or the owner EOA's activity. Trader context is read with the response and is not frozen by execution membership snapshots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_traded_at")]
    public DateTimeOffset? LastTradedAt { get; init; }

    /// <summary>
    /// 0xinsider profile path segment for this participant, present only when the execution wallet has a tracked trader: <c>@&lt;username&gt;</c> when that username resolves to the trader alone, otherwise the trader's lowercase wallet. Percent-encode the part after <c>@</c> and append to <c>https://0xinsider.com/profile/</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profile_segment")]
    public string? ProfileSegment { get; init; }

    [JsonPropertyName("maker_fill_count")]
    public required int MakerFillCount { get; init; }

    /// <summary>
    /// Exact decimal shares.
    /// </summary>
    [JsonPropertyName("filled_shares")]
    public required string FilledShares
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exact decimal USDC amount.
    /// </summary>
    [JsonPropertyName("filled_usdc")]
    public required string FilledUsdc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Participant share of the exact execution, from 0 through 100.
    /// </summary>
    [JsonPropertyName("share_pct")]
    public required string SharePct
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("match_breakdown")]
    public required IReadOnlyList<CounterpartyMatchBreakdown> MatchBreakdown
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CounterpartyParticipant? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CounterpartyKey.ValueEquals(other.CounterpartyKey)
            && ExecutionWallet.ValueEquals(other.ExecutionWallet)
            && IdentityStatus.ValueEquals(other.IdentityStatus)
            && ResolvedUserId.ValueEquals(other.ResolvedUserId)
            && WalletFamily.ValueEquals(other.WalletFamily)
            && ResolutionBlock.ValueEquals(other.ResolutionBlock)
            && ResolutionSource.ValueEquals(other.ResolutionSource)
            && DisplayName.ValueEquals(other.DisplayName)
            && Grade.ValueEquals(other.Grade)
            && LastTradedAt.ValueEquals(other.LastTradedAt)
            && ProfileSegment.ValueEquals(other.ProfileSegment)
            && MakerFillCount.ValueEquals(other.MakerFillCount)
            && FilledShares.ValueEquals(other.FilledShares)
            && FilledUsdc.ValueEquals(other.FilledUsdc)
            && SharePct.ValueEquals(other.SharePct)
            && MatchBreakdown.ValueEquals(other.MatchBreakdown)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CounterpartyKey);
        hash.AddValue(ExecutionWallet);
        hash.AddValue(IdentityStatus);
        hash.AddValue(ResolvedUserId);
        hash.AddValue(WalletFamily);
        hash.AddValue(ResolutionBlock);
        hash.AddValue(ResolutionSource);
        hash.AddValue(DisplayName);
        hash.AddValue(Grade);
        hash.AddValue(LastTradedAt);
        hash.AddValue(ProfileSegment);
        hash.AddValue(MakerFillCount);
        hash.AddValue(FilledShares);
        hash.AddValue(FilledUsdc);
        hash.AddValue(SharePct);
        hash.AddValue(MatchBreakdown);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
