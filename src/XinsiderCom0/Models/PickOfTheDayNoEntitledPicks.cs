using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// A successful current-day entitlement response when only unauthorized ranks have published. It carries an empty pick set, identity-free locked ranks and an upgrade message. Selection IDs, game identity, prices and unauthorized clocks are absent. Any scheduled or proof-pending rows are entitled rows.
/// </summary>
public record PickOfTheDayNoEntitledPicks
{
    /// <summary>
    /// Only locked ranks are published for this account.
    /// </summary>
    [JsonPropertyName("state")]
    public string State { get; } = "none";

    /// <summary>
    /// Current product date in America/New_York (YYYY-MM-DD).
    /// </summary>
    [JsonPropertyName("pick_date")]
    public required DateTimeOffset PickDate { get; init; }

    /// <summary>
    /// Empty: no entitled proof-readable picks are returned.
    /// </summary>
    [JsonPropertyName("picks")]
    [MaxLength(0)]
    public required IReadOnlyList<PickOfTheDay> Picks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Zero entitled proof-readable picks.
    /// </summary>
    [JsonPropertyName("pick_count")]
    public int PickCount { get; } = 0;

    /// <summary>
    /// Unauthorized unresolved published or scheduled ranks. Contains no game, provider identity, price, or identifying clock. Pro may upgrade to Max to open these ranks.
    /// </summary>
    [JsonPropertyName("locked_picks")]
    [MinLength(1)]
    public required IReadOnlyList<LockedPick> LockedPicks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Actionable status, including Upgrade to Max when only locked ranks are published.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Rank-ordered entitled selections that have not released. Every row retains release_at and kickoff; unauthorized scheduled ranks appear only in identity-free locked_picks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_picks")]
    public IReadOnlyList<ScheduledPickSlot>? ScheduledPicks { get; init; }

    /// <summary>
    /// Entitled published picks whose holder proof is unreadable, ordered by rank. Unauthorized ranks appear only in locked_picks and cannot trigger proof warming. Read retry_at for the next read.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proof_pending_picks")]
    public IReadOnlyList<ProofPendingPickSlot>? ProofPendingPicks { get; init; }

    /// <summary>
    /// Deprecated (#24157): always null. No replacement lineage was ever recorded in this field; the key stays so existing V1 clients keep parsing. Identify a pick by pick_id.
    /// </summary>
    [JsonPropertyName("supersedes_pick_id")]
    [RegularExpression("^[1-9][0-9]*$")]
    public required string? SupersedesPickId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PickOfTheDayNoEntitledPicks? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return State.ValueEquals(other.State)
            && PickDate.ValueEquals(other.PickDate)
            && Picks.ValueEquals(other.Picks)
            && PickCount.ValueEquals(other.PickCount)
            && LockedPicks.ValueEquals(other.LockedPicks)
            && Message.ValueEquals(other.Message)
            && ScheduledPicks.ValueEquals(other.ScheduledPicks)
            && ProofPendingPicks.ValueEquals(other.ProofPendingPicks)
            && SupersedesPickId.ValueEquals(other.SupersedesPickId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(State);
        hash.AddValue(PickDate);
        hash.AddValue(Picks);
        hash.AddValue(PickCount);
        hash.AddValue(LockedPicks);
        hash.AddValue(Message);
        hash.AddValue(ScheduledPicks);
        hash.AddValue(ProofPendingPicks);
        hash.AddValue(SupersedesPickId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
