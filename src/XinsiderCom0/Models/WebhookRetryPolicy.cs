using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record WebhookRetryPolicy
{
    [JsonPropertyName("max_attempts")]
    public int MaxAttempts { get; } = 8;

    [JsonPropertyName("terminal_status")]
    public string TerminalStatus { get; } = "dead_letter";

    /// <summary>
    /// Total wait from a delivery's first failed attempt to its last retry: 60, 120, 240, 480, 960, 1920 and 3600 seconds. A delivery still failing after that is dead_letter.
    /// </summary>
    [JsonPropertyName("retry_horizon_seconds")]
    public int RetryHorizonSeconds { get; } = 7380;

    /// <summary>
    /// Consecutive failed attempts, across all of this endpoint's deliveries, after which the endpoint is disabled and its queued deliveries are dead-lettered. Any successful attempt resets the count.
    /// </summary>
    [JsonPropertyName("disable_after_consecutive_failures")]
    public int DisableAfterConsecutiveFailures { get; } = 8;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
