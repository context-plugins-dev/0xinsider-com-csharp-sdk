using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record SmartMoneyFlowMarket
{
    [JsonPropertyName("market")]
    public required Market2 Market { get; init; }

    /// <summary>
    /// Sharp-money flow aggregate for the market (canonical; smart_money is a deprecated byte-identical alias).
    /// </summary>
    [JsonPropertyName("sharp_money")]
    public required SharpMoney1 SharpMoney { get; init; }

    /// <summary>
    /// Deprecated alias of sharp_money; byte-identical. Sunset 2027-02-01 (#29352): removed from V1 on that date; read sharp_money.
    /// </summary>
    [JsonPropertyName("smart_money")]
    public required SmartMoney1 SmartMoney { get; init; }

    [JsonPropertyName("timeframe")]
    public required string Timeframe { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
