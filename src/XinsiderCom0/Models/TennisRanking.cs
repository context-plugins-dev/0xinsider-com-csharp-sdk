using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// A provider-reported ATP/WTA singles rank with independent retrieval and expiry clocks. API-Tennis provides no ranking publication date. Retrieval time does not establish when the tour published the ranking.
/// </summary>
public record TennisRanking
{
    /// <summary>
    /// Provider-reported singles rank.
    /// </summary>
    [JsonPropertyName("rank")]
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int Rank { get; init; }

    /// <summary>
    /// The player ranking tour.
    /// </summary>
    [JsonPropertyName("tour")]
    public required TourTennisRanking Tour
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The standings provider.
    /// </summary>
    [JsonPropertyName("source")]
    public string Source { get; } = "api_tennis";

    /// <summary>
    /// Successful snapshot retrieval time in UTC, not ranking publication date.
    /// </summary>
    [JsonPropertyName("observed_at")]
    public required DateTimeOffset ObservedAt { get; init; }

    /// <summary>
    /// UTC deadline after which clients must hide this rank, including when an older game or pick response remains cached.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }
}
