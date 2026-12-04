using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ApiV1TraderPnlResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "trader_pnl";

    /// <summary>
    /// A trader's sports and esports daily P&amp;L object. <c>id</c>, <c>freshness_at</c>, <c>series_status</c> and <c>realized</c> are always present. The five sections -- <c>entries</c>, <c>stats</c>, <c>monthly</c>, <c>year_totals</c>, <c>drawdown</c> -- are present unless the request's <c>sections</c> parameter excluded them, so a request that sends no <c>sections</c> always carries all five. An excluded section is absent from the object, never null and never an empty array. While <c>series_status</c> is <c>pending</c> the sections are empty and never mean zero.
    /// </summary>
    [JsonPropertyName("data")]
    public required TraderPnl Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
