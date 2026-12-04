using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Positions;

/// <summary>
/// The inputs of the ListPositions operation.
/// </summary>
public sealed record ListPositionsRequest
{
    /// <summary>
    /// Maximum number of current positions to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Pagination cursor from previous response's next_cursor.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// live (default) reads the current value-ordered board. snapshot requires wallet and freezes up to 500 matching rows and 2 MB for up to five minutes. Keep consistency=snapshot and the same effective filters on every page; changing filters returns 400. A new first page from the same API key replaces its prior snapshot; replacement or expiry returns cursor_expired.
    /// </summary>
    public Consistency Consistency { get; init; } = Consistency.Live;

    /// <summary>
    /// Minimum current position value in USD. Defaults to 100 when omitted, or to 0 when wallet is present; send 0 to include every reconciled position.
    /// </summary>
    public double MinSize { get; init; } = 100d;

    /// <summary>
    /// Exact match against provider-backed market_canonical.category. Sports and esports only (#27311): a category outside them returns 400 bad_request with param category and names the accepted buckets.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Scope to one market. Accepts the raw provider condition_id or the mkt_-prefixed market id emitted by V1 responses. Combine with min_size=0 for every reconciled position in that market; an unknown id or a resolved market returns []. A market outside sports and esports returns 404 not_found with error.reason=market_out_of_scope (#27311). Without condition_id the board and wallet reads list sports and esports markets only.
    /// </summary>
    public string? ConditionId { get; init; }

    /// <summary>
    /// Scope to one wallet or a book of wallets (repeatable, up to 25 per request; comma-separated values inside one occurrence also work). Each value is a wallet address, a known username, or a trd_-prefixed trader id, resolved like /api/v1/trader/{address}. The response keeps the board's order and cursor, so pages of a book interleave wallets by current_value_usd. An address this API has never tracked returns its mirror rows or an empty list; a username or trader id that resolves to nothing is a 404 naming wallet; more than 25 values is a 400. min_size defaults to 0 when wallet is present.
    /// </summary>
    [MaxLength(25)]
    public IReadOnlyList<string>? Wallet { get; init; }

    /// <summary>
    /// Backward-compatible bracket alias for wallet. Repeatable; same values and limits.
    /// </summary>
    [MaxLength(25)]
    public IReadOnlyList<string>? WalletQuery { get; init; }

    /// <summary>
    /// Minimum trader grade allowlist. <c>A</c> matches S and A; <c>B</c> matches S, A, B; etc.
    /// </summary>
    public MinGrade? MinGrade { get; init; }

    /// <summary>
    /// Filter by the binary outcome side. <c>yes</c> maps to outcome_index=0, <c>no</c> to outcome_index=1.
    /// </summary>
    public SideListPositions? Side { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }

    /// <summary>
    /// Conditional GET validator from a previous ETag. Matching values return 304 Not Modified with an empty body.
    /// </summary>
    public string? IfNoneMatch { get; init; }
}
