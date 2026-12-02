using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

/// <summary>
/// The two counts <c>category_win_rate</c> is the ratio of, read from the same row: <c>wins / decided</c> equals the rate. Counts every resolved Polymarket market the wallet traded in the pick's canonical category (or in its game or league, when <c>category_win_rate_game</c> is present), at any position size; the counts are rebuilt daily. Present only with <c>category_win_rate_status</c> = <c>measured</c>; absent otherwise and on payloads predating the field.
/// </summary>
public record CategoryWinRecord0XinsiderComPickOfTheDayApi
{
    /// <summary>
    /// Resolved markets in the category that this wallet closed with a profit.
    /// </summary>
    [JsonPropertyName("wins")]
    [Minimum(0)]
    public required int Wins { get; init; }

    /// <summary>
    /// Resolved markets in the category that this wallet closed with a profit or a loss. A market resolved at zero realized P&amp;L is in neither count.
    /// </summary>
    [JsonPropertyName("decided")]
    [Minimum(0)]
    public required int Decided { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
