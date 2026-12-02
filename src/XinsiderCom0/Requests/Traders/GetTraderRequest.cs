using System.Collections.Generic;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Traders;

/// <summary>
/// The inputs of the GetTrader operation.
/// </summary>
public sealed record GetTraderRequest
{
    /// <summary>
    /// Ethereum wallet address (0x...), known trader username, or trd_-prefixed trader ID emitted by this API.
    /// </summary>
    public required string Address { get; init; }

    /// <summary>
    /// Backward-compatible alias for expand. Repeatable: strategy, categories, trust. quant_metrics is accepted and returns nothing since 2026-10-27.
    /// </summary>
    public IReadOnlyList<Expand0XinsiderComTradersApi>? Expand { get; init; }

    /// <summary>
    /// Include heavy fields and trust metadata. Repeatable: strategy, categories, trust. quant_metrics is accepted and returns nothing since 2026-10-27.
    /// </summary>
    public IReadOnlyList<Expand10XinsiderComTradersApi>? ExpandQuery { get; init; }

    /// <summary>
    /// Opt into a whole-response freshness ceiling in seconds. The server returns 200 only when data_quality.status is fresh and data_quality.as_of is no older than this value; otherwise it returns 409 with error.reason=freshness_ceiling_unsatisfied. No refresh or alternate read is attempted.
    /// </summary>
    [Minimum(0)]
    public long? MaxAgeS { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
