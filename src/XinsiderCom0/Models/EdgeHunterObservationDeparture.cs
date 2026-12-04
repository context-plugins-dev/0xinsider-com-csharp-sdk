using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// A market whose wider_holder card left this selection before kickoff, with why it left.
/// </summary>
public record EdgeHunterObservationDeparture
{
    /// <summary>
    /// Raw Polymarket condition id.
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("event_slug")]
    public required string? EventSlug { get; init; }

    /// <summary>
    /// Canonical sport bucket the departed card carried.
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryEdgeHunterObservationDeparture Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The departed card's admitted_by: most_held_48h on an admission=most_held_48h response.
    /// </summary>
    [JsonPropertyName("admitted_by")]
    public required AdmittedByEdgeHunterObservationDeparture AdmittedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Kickoff the departed card carried, in UTC. The entry leaves the list once it passes.
    /// </summary>
    [JsonPropertyName("game_start_time")]
    public required DateTimeOffset GameStartTime { get; init; }

    /// <summary>
    /// The departed card's observed_at: when its last evaluation finished.
    /// </summary>
    [JsonPropertyName("last_observed_at")]
    public required DateTimeOffset LastObservedAt { get; init; }

    /// <summary>
    /// snapshot_as_of of the first snapshot of this selection without the card.
    /// </summary>
    [JsonPropertyName("departed_at")]
    public required DateTimeOffset DepartedAt { get; init; }

    /// <summary>
    /// Why the market has no card: its terminal in this selection's funnel in the snapshot it left, and while that terminal reports a read that did not finish (holder_deadline_unavailable, provider_unavailable, holder_computation_unavailable, internal_unclassified), the terminal of each later snapshot until one answers; an answered reason stays, except as view=signals starts or stops listing the market. primary_slate_candidate: view=signals lists the market. While the entry stays, a later snapshot that read view=signals and no longer excludes the market replaces it with that snapshot's terminal, one that excludes the market replaces any other reason with it, and one with signals_as_of null leaves it as it is. capacity_limited: it lost its evaluation place without another outcome. missing_stored_market: the market was no longer in the stored market universe. Any other value means what it means in the funnel, for example split_holder_pile, no_current_graded_holder or resolved.
    /// </summary>
    [JsonPropertyName("reason")]
    public required EdgeHunterObservationTerminalReasonEdgeHunterObservationDeparture Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
