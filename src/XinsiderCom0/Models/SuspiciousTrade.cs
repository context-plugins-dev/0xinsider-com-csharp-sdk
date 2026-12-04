using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record SuspiciousTrade
{
    /// <summary>
    /// Prefixed ID (rf_...).
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Stored score that met the live flag threshold.
    /// </summary>
    [JsonPropertyName("suspicion_score")]
    [Minimum(60.0)]
    [Maximum(100.0)]
    public required double SuspicionScore { get; init; }

    /// <summary>
    /// The live scorer persists one threshold class.
    /// </summary>
    [JsonPropertyName("severity")]
    public string Severity { get; } = "flag";

    [JsonPropertyName("trader")]
    public required Trader0XinsiderComInsiderRadarApi Trader
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("market")]
    public required Market0XinsiderComInsiderRadarApi Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("scores")]
    public required Scores0XinsiderComInsiderRadarApi Scores
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Stored whale_alerts.suspicion_signals JSON from the scorer.
    /// </summary>
    [JsonPropertyName("evidence")]
    public required JsonElement Evidence { get; init; }

    /// <summary>
    /// Stored trade timestamp.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SuspiciousTrade? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && SuspicionScore.ValueEquals(other.SuspicionScore)
            && Severity.ValueEquals(other.Severity)
            && Trader.ValueEquals(other.Trader)
            && Market.ValueEquals(other.Market)
            && Scores.ValueEquals(other.Scores)
            && Evidence.ValueEquals(other.Evidence)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(SuspicionScore);
        hash.AddValue(Severity);
        hash.AddValue(Trader);
        hash.AddValue(Market);
        hash.AddValue(Scores);
        hash.AddValue(Evidence);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
