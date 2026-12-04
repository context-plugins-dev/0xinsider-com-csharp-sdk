using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record InsiderRadarFlagRaisedRequest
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
    public string Type { get; } = "insider_radar_flag_raised";

    /// <summary>
    /// When the producer recorded the event; for a trade event, the fill time. Retries resend the same body, so it is not the time of the attempt.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// <c>suspicious_trade_flagged</c> data (Pro and Max): a trade's suspicion score crossed the flag threshold for the first time. The deprecated spelling <c>insider_radar_flag_raised</c> delivers the same object until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("data")]
    public required SuspiciousTradeFlaggedData Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
