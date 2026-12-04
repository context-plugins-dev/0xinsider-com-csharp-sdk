using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Markets;

/// <summary>
/// The inputs of the ExploreMarkets operation.
/// </summary>
public sealed record ExploreMarketsRequest
{
    /// <summary>
    /// Filter by market category (case-insensitive). A canonical bucket name (e.g. Basketball) matches every provider member that folds into it (NBA, WNBA, NCAAB); a raw provider value also resolves to its bucket. Facet values are returned as the canonical bucket. Sports and esports only (#27411): a category outside them returns 400 bad_request with param category and names the accepted buckets.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Filter by market status. A market is closed once Polymarket has closed trading or it has resolved, and active otherwise; all returns both.
    /// </summary>
    public StatusActiveAll Status { get; init; } = StatusActiveAll.All;

    /// <summary>
    /// Filter by source platform. Explore is Polymarket-only; polymarket is the only supported value and the parameter is accepted for backward-compatibility but does not change the result set.
    /// </summary>
    public Platform0XinsiderComMarketsApi Platform { get; init; } = Platform0XinsiderComMarketsApi.Polymarket;

    /// <summary>
    /// Sort order for the discovery feed. <c>large_trades</c> ranks by large-trade activity; <c>whales</c> is its deprecated spelling and selects the same order until its sunset on 2027-02-01 (#29352); from then it answers 400 bad_request.
    /// </summary>
    public Sort0XinsiderComMarketsApi Sort { get; init; } = Sort0XinsiderComMarketsApi.Trending;

    /// <summary>
    /// Opaque pagination cursor from the previous response.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Page size. Out-of-range values are clamped to 1..48.
    /// </summary>
    [Minimum(1)]
    [Maximum(48)]
    public int Limit { get; init; } = 24;

    /// <summary>
    /// Keyword search against market titles. At most 64 characters before whitespace trimming.
    /// </summary>
    [MaxLength(64)]
    public string? Q { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
