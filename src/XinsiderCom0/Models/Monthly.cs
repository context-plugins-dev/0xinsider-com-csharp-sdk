using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record Monthly
{
    [JsonPropertyName("year")]
    public required int Year { get; init; }

    [JsonPropertyName("month")]
    public required int Month { get; init; }

    [JsonPropertyName("pnl")]
    public required double Pnl { get; init; }

    /// <summary>
    /// The month's entries[].markets_traded summed: a market traded on several days counts once a day. null when a day of the month has total_volume and no markets_traded, a day whose stored fills include a market outside sports and esports, where a sum would undercount. A day with no stored fill, or above 20 times the wallet's median day, adds 0.
    /// </summary>
    [JsonPropertyName("markets_traded")]
    public required int? MarketsTraded { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
