using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record WalletGradeChangedRequest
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
    public string Type { get; } = "wallet_grade_changed";

    /// <summary>
    /// When the producer recorded the event; for a trade event, the fill time. Retries resend the same body, so it is not the time of the attempt.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// <c>wallet_grade_changed</c> data (Pro and Max): a tracked wallet's grade moved on a re-grade.
    /// </summary>
    [JsonPropertyName("data")]
    public required WalletGradeChangedData Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
