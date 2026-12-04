using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Markets;

/// <summary>
/// The inputs of the ListSharpMoneyFlows operation.
/// </summary>
public sealed record ListSharpMoneyFlowsRequest
{
    /// <summary>
    /// Lookback window for grade-filtered whale flow aggregation.
    /// </summary>
    public Timeframe Timeframe { get; init; } = Timeframe._24H;

    /// <summary>
    /// Page size. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Opaque cursor from previous response's next_cursor. Encodes the first-page as_of timestamp, normalized effective filters, ranking and aggregate collection revisions, plus the last row's absolute net flow and condition_id. A changed filter or collection returns cursor_expired; request the first page again.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Filter by market category (case-insensitive). A canonical bucket name (e.g. Basketball) matches every provider member that folds into it (NBA, WNBA, NCAAB); a raw provider value also resolves to its bucket. Sports and esports only (#27306): a category outside them returns 400 bad_request with param category and names the accepted buckets.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Filter by source platform. all is a request-side no-op.
    /// </summary>
    public PlatformAll Platform { get; init; } = PlatformAll.All;

    /// <summary>
    /// Minimum latest trader grade included in the flow. Default B means S/A/B only; unranked traders are excluded.
    /// </summary>
    public MinGradeC MinGrade { get; init; } = MinGradeC.B;

    /// <summary>
    /// Optional post-aggregate flow direction filter.
    /// </summary>
    public Direction? Direction { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
