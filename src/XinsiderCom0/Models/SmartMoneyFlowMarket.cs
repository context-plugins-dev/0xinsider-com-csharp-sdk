using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record SmartMoneyFlowMarket
{
    [JsonPropertyName("market")]
    public required MarketSmartMoneyFlowMarket Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sharp-money flow aggregate for the market (canonical; smart_money is a deprecated byte-identical alias).
    /// </summary>
    [JsonPropertyName("sharp_money")]
    public required SharpMoneySmartMoneyFlowMarket SharpMoney
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Deprecated alias of sharp_money; byte-identical. Sunset 2027-02-01 (#29352): removed from V1 on that date; read sharp_money.
    /// </summary>
    [JsonPropertyName("smart_money")]
    public required SmartMoneySmartMoneyFlowMarket SmartMoney
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("timeframe")]
    public required string Timeframe
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
