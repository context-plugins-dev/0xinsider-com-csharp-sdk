using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using XinsiderCom0.Core;
using XinsiderCom0.Core.Authentication;
using XinsiderCom0.Core.Exceptions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Request;
using XinsiderCom0.Core.Response;
using XinsiderCom0.Errors;
using XinsiderCom0.Models;
using XinsiderCom0.Requests.Positions;

namespace XinsiderCom0.Api;

/// <summary>
/// Current prediction-market position snapshots from backend-owned mirrors.
/// </summary>
public sealed class Positions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Positions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List current positions (positions-board feed)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1PositionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPositionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the current positions-board feed backed by the wallet_positions mirror. Ordered by current_value_usd DESC with deterministic (wallet, condition_id, outcome_index) tiebreakers. Pre-reconcile rows (current_value_usd IS NULL) are excluded. Positions on resolved markets are excluded: a position leaves the feed when its market resolves, so a condition_id read of a resolved market returns no rows. Positions on markets outside sports and esports are excluded on every read, the board and wallet reads included. Cursor-paginated. Every filter pushes into SQL. Deep cursor pages cost the same as the first page: the value bounds and the cursor are index conditions, so a page never rescans the feed from the top. With wallet, the same feed is read for one wallet or a book of up to 25 wallets from each wallet's own ordered index range, so the pages are that wallet's complete reconciled binary open positions on sports and esports markets and the cost is the page, never the board. min_size defaults to 100 on the board read, so a request with no wallet and no min_size drops positions valued under 100 USD; with wallet it defaults to 0 instead. Send min_size=0 to include every reconciled position. What a wallet read does not return: positions with shares at 0 (closed), positions on resolved markets (redeemable or already redeemed), positions on markets outside sports and esports, rows the reconciler has not valued yet (current_value_usd IS NULL), and non-binary outcomes; per-row last_reconciled_at and freshness say how old each valuation is. Each row also carries additive <c>exact</c> source atoms as decimal strings with unit, scale and basis metadata; parse those values with decimal-safe arithmetic and do not reconstruct them from the display-safe numeric fields. The response adds a top-level <c>data_quality</c> object beside <c>data</c>, with positions, trader, and market groups owned by <c>wallet_positions.last_reconciled_at|updated_at</c>, <c>traders.last_synced</c>, and <c>market_canonical.last_refreshed_at</c>. Its stored clocks are part of the ETag; <c>meta</c> continues to hold transport cache facts.
    /// </remarks>
    public Task<ApiV1PositionsResponse> ListPositions(ListPositionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/positions"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("consistency", request.Consistency),
                new Param("min_size", request.MinSize),
                new Param("category", request.Category),
                new Param("condition_id", request.ConditionId),
                new Param("wallet", request.Wallet),
                new Param("wallet[]", request.WalletQuery),
                new Param("min_grade", request.MinGrade),
                new Param("side", request.Side),
            ],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1PositionsResponse>(),
            ListPositionsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
