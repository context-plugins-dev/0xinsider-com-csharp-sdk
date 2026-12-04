using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ExportSourceRange
{
    /// <summary>
    /// The first UTC day in the export file's pnl section, the wallet's sports and esports realized P&amp;L by day: the file's export_metadata.pnl_date_from. Null when that section has no day, including while pnl_series_status is pending.
    /// </summary>
    [JsonPropertyName("first_pnl_date")]
    public required DateTimeOffset? FirstPnlDate { get; init; }

    /// <summary>
    /// The last UTC day in the export file's pnl section: the file's export_metadata.pnl_date_to. Null when that section has no day.
    /// </summary>
    [JsonPropertyName("last_pnl_date")]
    public required DateTimeOffset? LastPnlDate { get; init; }

    /// <summary>
    /// Whether the export file's pnl section holds the wallet's sports and esports day series, the file's export_metadata.pnl_series_status. pending means 0xinsider has not computed the series yet: the dates are null and counts.pnl_days is 0, which then never means the wallet has no day. A wallet that traded no sports or esports market is ready with null dates and counts.pnl_days 0: it never gets a series, and with nothing stored completeness.status is empty (since 2026-10-29, #30620, #30657).
    /// </summary>
    [JsonPropertyName("pnl_series_status")]
    public required PnlSeriesStatus PnlSeriesStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The latest trade in the wallet's sports and esports markets. Null when it has none.
    /// </summary>
    [JsonPropertyName("latest_trade_at")]
    public required DateTimeOffset? LatestTradeAt { get; init; }

    /// <summary>
    /// Same instant as latest_trade_at: the latest activity of the markets the export holds.
    /// </summary>
    [JsonPropertyName("latest_market_activity_at")]
    public required DateTimeOffset? LatestMarketActivityAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
