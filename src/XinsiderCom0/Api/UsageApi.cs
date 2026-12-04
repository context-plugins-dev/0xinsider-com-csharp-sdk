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
using XinsiderCom0.Requests.UsageApi;

namespace XinsiderCom0.Api;

/// <summary>
/// Developer API budget and usage introspection.
/// </summary>
public sealed class UsageApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal UsageApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Inspect current API usage without spending primary request quota
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Usage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUsageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the authenticated caller sliding-window request budget, UTC-day usage and monthly quota. This control-plane endpoint remains available for a valid credential after paid data access lapses and does not increment the primary Redis rate-limit counter, monthly quota or API usage table; it shares a separate 100 reads/minute per-user inspection bucket with GET /api/v1/me. UTC-day totals use finalized quarter-hour rollups plus the disjoint raw interval through request time; unavailable rollup progress returns an error. Late accounting records retain their original UTC day when closed-period usage is read or the monthly budget is rebuilt. Current periods reflect persisted records and remain provisional; quota limits, prices and response fields are unchanged.
    /// </remarks>
    public Task<Usage> GetUsage(GetUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/usage"),
            [],
            [],
            [new HeaderParam("X-Query-Validation", request.XQueryValidation)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Usage>(),
            GetUsageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
