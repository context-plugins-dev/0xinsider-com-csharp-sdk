using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Full Edge Hunter observations list envelope. Required degradation_reasons explains the source-generation verdict; required coverage distinguishes source input, intentional capacity exclusions, source emissions, incomplete holder scans, selection and the returned page. The view literal distinguishes advanced collections, including empty pages.
/// </summary>
public record EdgeHunterObservationsResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("view")]
    public string View { get; } = "observations";

    [JsonPropertyName("data")]
    public required IReadOnlyList<EdgeHunterObservation> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Pass as cursor for the next page. Always sent; null on the last page.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    /// <summary>
    /// Completion time of the shared observation snapshot pinned by the cursor.
    /// </summary>
    [JsonPropertyName("snapshot_as_of")]
    public required DateTimeOffset SnapshotAsOf { get; init; }

    /// <summary>
    /// True when an operational failure or unknown provider-board, holder, directional, reconciliation, or internal completeness state made this snapshot partial. This is snapshot-wide and can retain degradation that the funnel's one-terminal-per-input accounting cannot represent. Inspect degradation_reasons for every recorded source-generation cause and its nullable canonical sport attribution. Intentional bounds do not by themselves set this field: capacity_limited rows remain fully accounted in the funnel, and a holder scan the one-page read leaves incomplete counts in coverage.incomplete_holder_markets; board_upcoming_status=not_configured is not a failure.
    /// </summary>
    [JsonPropertyName("degraded")]
    public required bool Degraded { get; init; }

    /// <summary>
    /// Sorted, deduplicated causes from the canonical all-sports generation, unchanged by category, cohort or selectors; with admission=most_held_48h, from that selection's generation. Empty exactly when degraded is false. Capacity-limited input, the one-page holder bound (holder_scan_complete=false) and board_upcoming_status=not_configured do not by themselves add a reason.
    /// </summary>
    [JsonPropertyName("degradation_reasons")]
    [UniqueItems]
    public required IReadOnlyList<EdgeHunterObservationDegradationReason> DegradationReasons
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Measured coverage of the frozen canonical observation generation and this requested page. For sports and esports reads, the first four counts remain global through category, cohort and all selectors; with admission=most_held_48h they count that selection's generation, where every wider_holder candidate it did not take is capacity_limited. They are neither a census of all provider markets nor a count of successfully evaluated holders. Selected and returned counts describe the requested projection. An unmappable legacy category synthesizes a zero-work empty generation with all six counts zero and no degradation reasons; it does not read the all-sports cache.
    /// </summary>
    [JsonPropertyName("coverage")]
    public required EdgeHunterObservationCoverage Coverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-sport accountable funnel for the full observation snapshot, returned on every page.
    /// </summary>
    [JsonPropertyName("funnel")]
    public required EdgeHunterFunnelReport Funnel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Normalized axes requested with a selector or category; omitted on an unselected default read.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selection")]
    public EdgeHunterSelectionVariantKmgtju? Selection { get; init; }

    /// <summary>
    /// Echoes the opt-in admission rule a request named; omitted on a default read. When present, data, funnel, coverage, degraded and degradation_reasons describe that selection, not the default one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("admission")]
    public Admission? Admission { get; init; }

    /// <summary>
    /// cohort=wider_holder only, for the default selection and for admission=most_held_48h: markets that had a wider_holder card in an earlier snapshot of the same selection, have none in this one, and have not kicked off. Newest departed_at first. An entry stays until the game_start_time it carries passes, and leaves as soon as the market has a card again; while it stays, its reason changes only while it reports an unfinished read or when view=signals starts or stops listing the market (see reason), and a later departure of the same market is a new entry. Filtered by the same category and selectors as data, and identical on every page of one snapshot. At most 336 entries; when more are open, the oldest departures leave first. An empty array means no card of this selection is departed. Omitted on in_play and emerging_pile, and on a snapshot that could not establish its departures, never reported as an empty array. Tracking that restarts after its record is lost starts empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("departures")]
    [MaxLength(336)]
    public IReadOnlyList<EdgeHunterObservationDeparture>? Departures { get; init; }

    /// <summary>
    /// The ranked_at of the view=signals snapshot whose listed markets this snapshot excluded from wider_holder as primary_slate_candidate. The refresh that computed this snapshot read it as it started, so it can be one refresh older than the view=signals snapshot a reader sees at the same moment. null when no view=signals snapshot could be read: that refresh excluded no market, and the funnel counts no primary_slate_candidate. Omitted on an unmappable legacy category, which reads no generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signals_as_of")]
    public DateTimeOffset? SignalsAsOf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EdgeHunterObservationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && View.ValueEquals(other.View)
            && Data.ValueEquals(other.Data)
            && HasMore.ValueEquals(other.HasMore)
            && NextCursor.ValueEquals(other.NextCursor)
            && SnapshotAsOf.ValueEquals(other.SnapshotAsOf)
            && Degraded.ValueEquals(other.Degraded)
            && DegradationReasons.ValueEquals(other.DegradationReasons)
            && Coverage.ValueEquals(other.Coverage)
            && Funnel.ValueEquals(other.Funnel)
            && Meta.ValueEquals(other.Meta)
            && Selection.ValueEquals(other.Selection)
            && Admission.ValueEquals(other.Admission)
            && Departures.ValueEquals(other.Departures)
            && SignalsAsOf.ValueEquals(other.SignalsAsOf)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(View);
        hash.AddValue(Data);
        hash.AddValue(HasMore);
        hash.AddValue(NextCursor);
        hash.AddValue(SnapshotAsOf);
        hash.AddValue(Degraded);
        hash.AddValue(DegradationReasons);
        hash.AddValue(Coverage);
        hash.AddValue(Funnel);
        hash.AddValue(Meta);
        hash.AddValue(Selection);
        hash.AddValue(Admission);
        hash.AddValue(Departures);
        hash.AddValue(SignalsAsOf);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
