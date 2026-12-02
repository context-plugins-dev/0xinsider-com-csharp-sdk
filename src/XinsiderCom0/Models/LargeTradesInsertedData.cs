using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// <c>large_trades_inserted</c> data (Pro and Max): new large trades were ingested. It carries a count and no trade; subscribe to <c>large_trade_inserted_v2</c> for the trade itself. The deprecated spelling <c>whale_trades_inserted</c> delivers the same object until its sunset on 2027-02-01 (#29352).
/// </summary>
public record LargeTradesInsertedData
{
    /// <summary>
    /// Large trades the producing batch admitted.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
