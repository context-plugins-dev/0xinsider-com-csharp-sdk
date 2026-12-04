using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record Replay
{
    /// <summary>
    /// The request cursor in canonical form (an id-only cursor is re-encoded), or the zero position when omitted.
    /// </summary>
    [JsonPropertyName("from_cursor")]
    public required string FromCursor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Identical to next_cursor. After a full page, the cursor of the last event; after a page that is not full, the commit horizon itself, since every row below it, matching or not, has been examined. An empty page therefore still advances.
    /// </summary>
    [JsonPropertyName("to_cursor")]
    public required string ToCursor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// whale_alerts.id component of the request cursor (0 when omitted).
    /// </summary>
    [JsonPropertyName("from_sequence")]
    [Minimum(0)]
    public required int FromSequence { get; init; }

    /// <summary>
    /// whale_alerts.id of the last event on this page, or from_sequence when the page is empty. Can sit below the position next_cursor encodes after a page that is not full.
    /// </summary>
    [JsonPropertyName("to_sequence")]
    [Minimum(0)]
    public required int ToSequence { get; init; }

    /// <summary>
    /// Events are ordered by the position at which their write became visible (whale_alerts.inserted_xid), then by whale_alerts.id, and a page is bounded by the oldest write transaction still open when it was read. Before 2026-09-22 this read whale_alerts_id_asc; that order could skip a late-committing lower id (#16180).
    /// </summary>
    [JsonPropertyName("ordering")]
    public string Ordering { get; } = "commit_visibility_then_id_asc";

    /// <summary>
    /// True when committed whale-trade rows newer than this page's commit-visibility horizon exist. They are held until every older write transaction has finished and are served on a later request, so a caught_up page with this true is not the end of the stream: poll again. A long open write transaction on the database (a single-transaction backfill) is what keeps this true for more than a few seconds.
    /// </summary>
    [JsonPropertyName("pending_beyond_horizon")]
    public required bool PendingBeyondHorizon { get; init; }

    /// <summary>
    /// The effective filter set this page ran with and next_cursor is bound to. Absent on an unfiltered walk.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public Filters? Filters { get; init; }

    /// <summary>
    /// The expansions applied to every event on this page; empty when none.
    /// </summary>
    [JsonPropertyName("expand")]
    public required IReadOnlyList<Expand> Expand
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Replay? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FromCursor.ValueEquals(other.FromCursor)
            && ToCursor.ValueEquals(other.ToCursor)
            && FromSequence.ValueEquals(other.FromSequence)
            && ToSequence.ValueEquals(other.ToSequence)
            && Ordering.ValueEquals(other.Ordering)
            && PendingBeyondHorizon.ValueEquals(other.PendingBeyondHorizon)
            && Filters.ValueEquals(other.Filters)
            && Expand.ValueEquals(other.Expand)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FromCursor);
        hash.AddValue(ToCursor);
        hash.AddValue(FromSequence);
        hash.AddValue(ToSequence);
        hash.AddValue(Ordering);
        hash.AddValue(PendingBeyondHorizon);
        hash.AddValue(Filters);
        hash.AddValue(Expand);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
