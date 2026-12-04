using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record LiveSportsUpdatedRequest
{
    /// <summary>
    /// Stable event id, identical across retries of the same logical event.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("type")]
    public string Type { get; } = "live_sports_updated";

    /// <summary>
    /// When the producer recorded the event; for a trade event, the fill time. Retries resend the same body, so it is not the time of the attempt.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// <c>live_sports_updated</c> data: one bounded pulse for one live game. A pulse fires when a material field moved since this game's previous delivered pulse (<c>scores</c>, <c>status</c>, <c>period</c>, <c>live</c>, <c>ended</c>), at most once per game per 20 seconds. A <c>live</c> or <c>ended</c> transition is exempt from that interval, and the game clock alone never fires a pulse. Suppressed frames are folded into the next pulse's <c>changed</c>, and its body carries the current state.
    /// </summary>
    [JsonPropertyName("data")]
    public required LiveSportsUpdatedData Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
