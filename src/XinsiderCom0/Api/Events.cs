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
using XinsiderCom0.Requests.Events;

namespace XinsiderCom0.Api;

/// <summary>
/// Durable public event replay streams.
/// </summary>
public sealed class Events
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Events(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Replay public large-trade events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1EventsFeedSinceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEventReplaySinceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns durable public large-trade events strictly after an opaque cursor, in commit order: events are ordered by the position at which their write became visible to every reader (whale_alerts.inserted_xid), then by whale_alerts.id, and a page never reaches past the oldest write transaction still open when it was read. A trade whose id is lower than one already delivered but whose write finished later is therefore delivered on a later request instead of being skipped (#16180). This is a separate API-key contract from the browser/session /api/events/feed stream: browser-only and private alert, following, radar, and position patch events are excluded until they have a durable public outbox. Carries large trades on sports and esports markets only (#27430).
    /// </remarks>
    public Task<ApiV1EventsFeedSinceResponse> GetEventReplaySince(GetEventReplaySinceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/events/feed/since"),
            [],
            [
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
                new Param("trader", request.Trader),
                new Param("condition_id", request.ConditionId),
                new Param("min_grade", request.MinGrade),
                new Param("min_size", request.MinSize),
                new Param("expand[]", request.Expand),
                new Param("expand", request.ExpandQuery),
            ],
            [new HeaderParam("X-Query-Validation", request.XQueryValidation)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1EventsFeedSinceResponse>(),
            GetEventReplaySinceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
