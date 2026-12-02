using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Leaderboard;

/// <summary>
/// The inputs of the ListTrendingWallets operation.
/// </summary>
public sealed record ListTrendingWalletsRequest
{
    /// <summary>
    /// Polymarket's weekly leaderboard caps the ranked set at 50 wallets; requests above 50 still return at most 50. Out-of-range values are clamped to 1..50.
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Opaque pagination cursor from a previous response, bound to its effective limit, window and ranked-board generation. A changed board or request scope returns error.reason=cursor_expired; legacy page-only cursors must restart from page one.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Trailing window.
    /// </summary>
    public Window0XinsiderComLeaderboardApi Window { get; init; } = Window0XinsiderComLeaderboardApi._7D;

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
