using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Markets;

/// <summary>
/// The inputs of the GetMarketHolders operation.
/// </summary>
public sealed record GetMarketHoldersRequest
{
    /// <summary>
    /// Market condition ID. Accepts the raw provider-backed condition_id returned by /api/v1/markets/search or the mkt_-prefixed market.id emitted by V1 responses.
    /// </summary>
    public required string ConditionId { get; init; }

    /// <summary>
    /// Keep holders netting one side. <c>all</c> (default) lists both.
    /// </summary>
    public OutcomeGetMarketHolders Outcome { get; init; } = OutcomeGetMarketHolders.All;

    /// <summary>
    /// Narrow within the graded cohort: <c>S</c> keeps S, <c>A</c> keeps S and A, <c>B</c> (default) keeps S, A and B. <c>C</c>, <c>D</c> and <c>F</c> are rejected with 400: the route lists the S/A/B cohort only. The cohort is the wallet's current grade (<c>traders.latest_grade</c>), so no value here reaches a C, D, F or ungraded holder; those are counted only in <c>scan.wallet_count</c>. <c>min_grade=D</c> on GET /api/v1/positions does return C and D, which is one of the three reasons the two routes' counts differ for the same market.
    /// </summary>
    public MinGradeVariantEjgovv MinGrade { get; init; } = MinGradeVariantEjgovv.B;

    /// <summary>
    /// Maximum holders per page. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Opaque pagination cursor from the previous response's next_cursor. New cursors carry an absolute next offset bound to normalized condition_id, outcome and effective min_grade, so limit can change without skipping or repeating rows on the same roster. Different market/filter bindings return 400 bad_request with param=cursor; omitted filters match all/B and mkt_-prefixed IDs match their raw condition_id. Page-only cursors from before 2026-10-02 are no longer accepted and return 400 bad_request with param=cursor; restart without a cursor. A cursor remains valid across roster refreshes, which can still repeat or skip holders as the live roster changes.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
