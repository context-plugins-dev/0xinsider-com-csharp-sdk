using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Data0XinsiderComUsageApi
{
    [JsonPropertyName("rate_limit")]
    public required RateLimit RateLimit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// UTC-day usage count. Current V1 has no daily hard cap, so limit and remaining are null rather than synthesized.
    /// </summary>
    [JsonPropertyName("daily_usage")]
    public required DailyUsage DailyUsage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The monthly request quota (#16111): where the account stands against the requests the current Pro or Max plan includes per UTC calendar month. Reading it here spends nothing. null only when the month's count could not be read for this response.
    /// </summary>
    [JsonPropertyName("monthly_quota")]
    public required MonthlyQuota? MonthlyQuota { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
