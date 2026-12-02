using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ExportCounts
{
    /// <summary>
    /// The days in the export file's pnl section, the wallet's sports and esports realized P&amp;L by UTC day: the file's export_metadata.pnl_rows, at most its earliest 3650 days. 0 while source_range.pnl_series_status is pending, and 0 with it ready for a wallet that traded no sports or esports market.
    /// </summary>
    [JsonPropertyName("pnl_days")]
    public required int PnlDays { get; init; }

    /// <summary>
    /// The wallet's sports and esports markets: the rows of the export's markets section, before its 50,000-row cap.
    /// </summary>
    [JsonPropertyName("exported_markets")]
    public required int ExportedMarkets { get; init; }

    /// <summary>
    /// Estimated trades in the wallet's sports and esports markets: the summed trade counts of those markets. The file counts its own rows in generation.source_watermarks.trades.rows.
    /// </summary>
    [JsonPropertyName("estimated_trade_rows")]
    public required int EstimatedTradeRows { get; init; }

    /// <summary>
    /// Estimated file size from estimated_trade_rows and exported_markets.
    /// </summary>
    [JsonPropertyName("estimated_size_mb")]
    public required double EstimatedSizeMb { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
