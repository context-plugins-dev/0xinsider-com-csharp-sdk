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
using XinsiderCom0.Requests.Leaderboard;

namespace XinsiderCom0.Api;

/// <summary>
/// Ranked trader discovery and category/strategy leaderboards.
/// </summary>
public sealed class Leaderboard
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Leaderboard(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get trader leaderboard
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LeaderboardResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLeaderboardError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns ranked traders (grades S/A/B) sorted by score descending. Supports cursor pagination and optional category/strategy filters.
    /// </remarks>
    public Task<ApiV1LeaderboardResponse> ListLeaderboard(ListLeaderboardRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/leaderboard"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("category", request.Category),
                new Param("strategy", request.Strategy),
            ],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LeaderboardResponse>(),
            ListLeaderboardError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List trending wallets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LeaderboardTrendingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTrendingWalletsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns wallets ranked by Polymarket weekly/monthly P&amp;L (Polymarket-only discovery), with opaque page-cursor pagination. trending_pnl_usd and the by-PNL row order come from Polymarket's canonical leaderboard (data-api.polymarket.com/v2/leaderboard?time_period=week|month&amp;sort_by=PNL), not a locally summed realized-leaf total. Each row also carries window volume, distinct markets, grade, hot-streak tier, and daily_pnl_series: the wallet's sports and esports realized P&amp;L on each UTC day of the window, with daily_pnl_series_status ready or pending (pending: the series is empty and never means zero). It leaves out non-sports markets, so it does not sum to trending_pnl_usd. The response comes from a retained Redis board: meta.cached is true, and meta.cache_age_s reports the original board age when known (omitted when unknown). A backend read of a board at least 120 seconds old attempts a detached refresh; after a quiet spell a product board may be up to a day old. HTTP freshness ends at 120 seconds; max-age plus stale-while-revalidate cannot exceed the remaining original retention. Unknown age grants no cache window. A true cold read returns 503 (warming, retry-after), never a fabricated ranking. Polymarket-only: the read model filters platform = 'polymarket'. Cursors are bound to the effective limit, window and ranked-board generation; a changed board or request scope returns 400 with error.reason=cursor_expired, and legacy page-only cursors must restart from page one.
    /// </remarks>
    public Task<ApiV1LeaderboardTrendingResponse> ListTrendingWallets(ListTrendingWalletsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/leaderboard/trending"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("window", request.Window),
            ],
            [new HeaderParam("X-Query-Validation", request.XQueryValidation)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LeaderboardTrendingResponse>(),
            ListTrendingWalletsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
