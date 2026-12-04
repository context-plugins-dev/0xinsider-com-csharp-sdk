using System.Collections.Generic;
using XinsiderCom0.Core.Validation.Attributes;
using XinsiderCom0.Models.AnyOf;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Events;

/// <summary>
/// The inputs of the GetEventReplaySince operation.
/// </summary>
public sealed record GetEventReplaySinceRequest
{
    /// <summary>
    /// Opaque event replay cursor returned as next_cursor by a prior response. The cursor maps to the global (whale_alerts.inserted_xid, whale_alerts.id) commit-order position, is valid across backend replicas, and is bound to the filter set the walk ran with (trader, condition_id, min_grade, min_size): presenting it under different filters answers 400 bad_request with error.reason cursor_expired, and the walk restarts without a cursor. Cursors issued before 2026-09-22 (id-only) stay accepted and are bound to no filters. Omit to fetch the latest durable public suffix.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum durable public whale-trade events to return. Out-of-range values are clamped to 1..100.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Only this wallet's trades: a wallet address, trd_-prefixed trader id or username resolved against the traders table. Bound to the cursor: a cursor issued under other filters answers 400 with error.reason cursor_expired. An unknown trader matches nothing and the walk still advances.
    /// </summary>
    public string? Trader { get; init; }

    /// <summary>
    /// Only trades on this market: the raw provider condition_id or its mkt_-prefixed id. Bound to the cursor.
    /// </summary>
    public string? ConditionId { get; init; }

    /// <summary>
    /// Only trades by wallets at this grade or better (S best), read from the wallet's newest ranking at request time; a wallet with no grade never passes. Bound to the cursor.
    /// </summary>
    public MinGradeGetEventReplaySince? MinGrade { get; init; }

    /// <summary>
    /// Only trades of at least this USD amount. Decimal and scientific query spellings normalize exactly to cents, rounding half away from zero; maximum 1e15 USD. Pass the dataset continuation decimal string unchanged to preserve the bound. Bound to the cursor.
    /// </summary>
    public MinSize? MinSize { get; init; }

    /// <summary>
    /// Backward-compatible alias for expand. Repeatable: trade.
    /// </summary>
    public IReadOnlyList<ExpandGetEventReplaySince>? Expand { get; init; }

    /// <summary>
    /// Repeatable. trade adds the public trade read to every event (the object GET /api/v1/whale-trades/{id} returns for it), from one query per page, so a page of 100 events needs no per-event detail request. Not bound to the cursor: switch it on or off mid-walk.
    /// </summary>
    public IReadOnlyList<Expand>? ExpandQuery { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
