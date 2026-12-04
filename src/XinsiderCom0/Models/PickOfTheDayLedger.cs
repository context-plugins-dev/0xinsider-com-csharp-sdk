using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.OneOf;

namespace XinsiderCom0.Models;

/// <summary>
/// The commitment ledger: every published pick, ascending, in the state its commitment is actually in. The counts are derived from entries in the same pass that builds it.
/// </summary>
public record PickOfTheDayLedger
{
    /// <summary>
    /// One entry per published (pick_date, pick_rank), ascending by pick_date then pick_rank.
    /// </summary>
    [JsonPropertyName("entries")]
    public required IReadOnlyList<PickOfTheDayLedgerEntry> Entries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of entries, all states included.
    /// </summary>
    [JsonPropertyName("entry_count")]
    public required int EntryCount { get; init; }

    /// <summary>
    /// Entries committed to and not yet settled.
    /// </summary>
    [JsonPropertyName("sealed_count")]
    public required int SealedCount { get; init; }

    /// <summary>
    /// Entries committed to and verifiable now.
    /// </summary>
    [JsonPropertyName("opened_count")]
    public required int OpenedCount { get; init; }

    /// <summary>
    /// Entries carrying no commitment, so provable by nothing: the honest size of the unprovable part of the record. It only stops growing; no pick is ever retro-sealed.
    /// </summary>
    [JsonPropertyName("uncommitted_count")]
    public required int UncommittedCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PickOfTheDayLedger? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Entries.ValueEquals(other.Entries)
            && EntryCount.ValueEquals(other.EntryCount)
            && SealedCount.ValueEquals(other.SealedCount)
            && OpenedCount.ValueEquals(other.OpenedCount)
            && UncommittedCount.ValueEquals(other.UncommittedCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Entries);
        hash.AddValue(EntryCount);
        hash.AddValue(SealedCount);
        hash.AddValue(OpenedCount);
        hash.AddValue(UncommittedCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
