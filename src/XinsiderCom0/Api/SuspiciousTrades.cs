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
using XinsiderCom0.Requests.SuspiciousTrades;

namespace XinsiderCom0.Api;

/// <summary>
/// Trades whose recorded suspicion score meets the live flag threshold.
/// </summary>
public sealed class SuspiciousTrades
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SuspiciousTrades(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get suspicious trade by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1SuspiciousTradesResponseGetSuspiciousTrade"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSuspiciousTradeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one suspicious trade by raw whale_alerts.id or the rf_-prefixed id emitted by list responses. A flag on a market outside sports and esports returns 404 not_found with error.reason=market_out_of_scope (#27305); stop requesting it. Canonical since 2026-09-23; GET /api/v1/insider-radar/{id} is its deprecated alias and keeps answering object: radar_flag.
    /// </remarks>
    public Task<ApiV1SuspiciousTradesResponseGetSuspiciousTrade> GetSuspiciousTrade(GetSuspiciousTradeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/suspicious-trades/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1SuspiciousTradesResponseGetSuspiciousTrade>(),
            GetSuspiciousTradeError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get suspicious trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1SuspiciousTradesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSuspiciousTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stored trades whose recorded suspicion score meets the live flag threshold. Evidence contains the scorer's stored signals. Cursor-paginated by suspicion score. mode=live (default) uses fresh cached pages; mode=stable pins pagination to one published scoring generation and returns cursor_expired when scores or filters change. Sports and esports markets only (#27305): a flag on a market outside product scope is not listed, and the detail route answers it 404 not_found with error.reason=market_out_of_scope. Canonical since 2026-09-23; GET /api/v1/insider-radar is its deprecated alias.
    /// </remarks>
    public Task<ApiV1SuspiciousTradesResponse> ListSuspiciousTrades(ListSuspiciousTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/suspicious-trades"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("min_suspicion", request.MinSuspicion),
                new Param("severity", request.Severity),
                new Param("mode", request.Mode),
            ],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1SuspiciousTradesResponse>(),
            ListSuspiciousTradesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
