using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record LargeTradesInsertedRequest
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
    public string Type { get; } = "large_trades_inserted";

    /// <summary>
    /// When the producer recorded the event; for a trade event, the fill time. Retries resend the same body, so it is not the time of the attempt.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// <c>large_trades_inserted</c> data (Pro and Max): new large trades were ingested. It carries a count and no trade; subscribe to <c>large_trade_inserted_v2</c> for the trade itself. The deprecated spelling <c>whale_trades_inserted</c> delivers the same object until its sunset on 2027-02-01 (#29352).
    /// </summary>
    [JsonPropertyName("data")]
    public required LargeTradesInsertedData Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
