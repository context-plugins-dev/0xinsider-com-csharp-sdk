using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Combos;

/// <summary>
/// The inputs of the ListComboFills operation.
/// </summary>
public sealed record ListComboFillsRequest
{
    /// <summary>
    /// CSV of pending, won, or lost; all clears the filter. Unknown results appear only in unfiltered lists.
    /// </summary>
    public string? Result { get; init; }

    /// <summary>
    /// CSV of 2, 3, 4, or 5+; all clears the filter. A combo matches any named pick count.
    /// </summary>
    public string? Legs { get; init; }

    /// <summary>
    /// Minimum collateral in whole USDC.
    /// </summary>
    [Minimum(0)]
    [Maximum(1000000000)]
    public int MinStake { get; init; } = 0;

    /// <summary>
    /// 0 disables the filter; otherwise use 2..1000000. Minimum shares per dollar at execution.
    /// </summary>
    [Minimum(0)]
    [Maximum(1000000)]
    public int MinMultiplier { get; init; } = 0;

    /// <summary>
    /// CSV of S, A, B, C, D, F; all clears the filter. Ungraded wallets do not match.
    /// </summary>
    public string? Grades { get; init; }

    /// <summary>
    /// CSV of nfl, ncaaf, nba, wnba, baseball, hockey, soccer, tennis, table-tennis, esports, mma, boxing, golf, cricket, f1, pickleball; all clears the filter. Matches when any leg belongs to a selected sport.
    /// </summary>
    public string? Sports { get; init; }

    /// <summary>
    /// Recent is newest first; largest ranks collateral; payout ranks buy-fill shares and excludes sells.
    /// </summary>
    public Sort Sort { get; init; } = Sort.Recent;

    /// <summary>
    /// Defaults to all for recent and 24h for largest or payout.
    /// </summary>
    public Window? Window { get; init; }

    /// <summary>
    /// Page size. Integer values outside the range are clamped to 1..200.
    /// </summary>
    [Minimum(1)]
    [Maximum(200)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Exclusive block_number:log_index cursor for recent only; send the returned next_cursor unchanged.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Offset for ranked largest or payout ordering; use returned next_offset.
    /// </summary>
    [Minimum(0)]
    [Maximum(5000)]
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// ETag from a prior response; a matching representation returns 304.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
