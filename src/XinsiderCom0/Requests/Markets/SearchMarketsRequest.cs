using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Markets;

/// <summary>
/// The inputs of the SearchMarkets operation.
/// </summary>
public sealed record SearchMarketsRequest
{
    /// <summary>
    /// Search query. Must be 1-512 characters before whitespace trimming and non-empty after trimming.
    /// </summary>
    [StringLength(512, MinimumLength = 1)]
    public required string Q { get; init; }

    /// <summary>
    /// Maximum number of matching markets to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Pagination cursor from previous response's next_cursor.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Filter by market status. A market is closed once Polymarket has closed trading or it has resolved, and active otherwise; all returns both.
    /// </summary>
    public StatusActiveAll Status { get; init; } = StatusActiveAll.All;

    /// <summary>
    /// Filter by category. Sports and esports only (#27411): a category outside them returns 400 bad_request with param category and names the accepted buckets.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
