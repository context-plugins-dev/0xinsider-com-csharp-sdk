using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record TraderExportSourceWatermarks
{
    [JsonPropertyName("positions")]
    public required TraderExportPositionWatermark Positions { get; init; }

    [JsonPropertyName("pnl")]
    public required TraderExportPnlWatermark Pnl { get; init; }

    [JsonPropertyName("categories")]
    public required TraderExportCategoryWatermark Categories { get; init; }

    [JsonPropertyName("trades")]
    public required TraderExportTradeWatermark Trades { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
