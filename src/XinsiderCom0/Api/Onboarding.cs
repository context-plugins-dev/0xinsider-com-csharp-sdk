using System;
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
using XinsiderCom0.Requests.Onboarding;

namespace XinsiderCom0.Api;

/// <summary>
/// Self-serve agent registration: a sandbox key with no account, and the path to live access.
/// </summary>
public sealed class Onboarding
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Onboarding(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Register an agent for a sandbox key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1AgentsRegisterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Self-serve agent onboarding: no account, no request body, no human step. Returns a sandbox API key (oxi_sk_test_...) and the path to live access. The key works only on the sandbox server (https://0xinsider.com/sandbox/api/v1), where it is optional: send it as Authorization: Bearer to exercise the credential path, and the sandbox answers a malformed key with the production 401. Nothing is stored, so the key cannot be listed or revoked and does not expire; register again for a new one. The live API answers a sandbox key with 401 invalid_api_key and error.reason sandbox_api_key. Live data needs an account with an active Pro subscription, and either an oxi_sk_live_ key from https://0xinsider.com/developers or an OAuth access token (https://0xinsider.com/auth.md). The request body is not read.
    /// </remarks>
    public Task<ApiV1AgentsRegisterResponse> RegisterAgent(RegisterAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/agents/register"),
            [],
            [],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1AgentsRegisterResponse>(),
            RegisterAgentError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
