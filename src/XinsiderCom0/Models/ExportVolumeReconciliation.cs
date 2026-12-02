using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ExportVolumeReconciliation
{
    /// <summary>
    /// Deprecated (#30499): always null since 2026-10-29. It held Polymarket's volume across every market of the wallet, which reconciles nothing against the sports and esports exported_activity_volume; the key stays so existing V1 clients keep parsing. Read exported_activity_volume for the wallet's sports and esports volume.
    /// </summary>
    [JsonPropertyName("provider_lifetime_volume")]
    public required double? ProviderLifetimeVolume { get; init; }

    /// <summary>
    /// Volume in USD, buys and sells, in sports and esports markets, each fill's size times its price with fees excluded, summed over the wallet's stored daily volume rows (from the fills 0xinsider stores for the wallet): the export file's summary.volume_reconciliation.exported_activity_volume, not the sum of its pnl[].total_volume, which is null on a day the trade rollups do not cover. Never Polymarket's share count. Null when any of those rows has no volume: a sum over the other days would be a partial subtotal.
    /// </summary>
    [JsonPropertyName("exported_activity_volume")]
    public required double? ExportedActivityVolume { get; init; }

    /// <summary>
    /// Cost basis in USD summed over the wallet's sports and esports markets, the markets section of the export.
    /// </summary>
    [JsonPropertyName("exported_market_cost_basis")]
    public required double ExportedMarketCostBasis { get; init; }

    /// <summary>
    /// Always null. provider_lifetime_volume covered every market and exported_activity_volume sports and esports markets only, so their difference measured nothing; the field stays so existing clients keep parsing the object.
    /// </summary>
    [JsonPropertyName("provider_activity_volume_gap")]
    public required double? ProviderActivityVolumeGap { get; init; }

    /// <summary>
    /// Always null, for the same reason as provider_activity_volume_gap.
    /// </summary>
    [JsonPropertyName("activity_volume_coverage")]
    public required double? ActivityVolumeCoverage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
