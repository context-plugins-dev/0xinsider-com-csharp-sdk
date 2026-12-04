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
using XinsiderCom0.Requests.PickOfTheDayApi;

namespace XinsiderCom0.Api;

/// <summary>
/// One sourced sharp-money call a day: the side profitable wallets are backing, with pre-game odds, the holders, and the track record.
/// </summary>
public sealed class PickOfTheDayApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PickOfTheDayApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get today's Pick of the Day
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1PickOfTheDayResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPickOfTheDayError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns entitled published picks for the current product day. Pro includes five selections in total: the designated free selection and the first four non-free selections in publication order. Max opens every available selection, up to twenty-five. A day can include multiple selections from the same game. Same-game picks share exposure and need not be independent; retain each <c>pick_id</c> instead of deduplicating by game. Both read resolved picks. Publication prices and backing are frozen; a prior day never appears here, so use the archive.
    /// <para>
    /// Stable <c>pick_id</c> values identify selections. <c>publication_order</c> describes presentation and <c>is_free_selection</c> describes access; neither is a quality rating. Standing selections retain their identity, slot, and release schedule. Later additions fill available slots. Historical IDs, order, and proof bytes remain unchanged.
    /// </para>
    /// <para>
    /// Unauthorized unresolved selections appear only as identity-free <c>locked_picks</c> containing <c>pick_rank</c> and <c>required_tier</c>. When only locked selections are published, HTTP 200 carries <c>state=none</c>, <c>picks=[]</c>, <c>pick_count=0</c>, and an Upgrade to Max message. Proof warming applies only to entitled picks.
    /// </para>
    /// <para>
    /// <c>scheduled_picks</c> contains only entitled slots and retains required <c>release_at</c> and <c>kickoff</c>. Unauthorized scheduled selections expose no game identity or release time.
    /// </para>
    /// <para>
    /// When no active pick is available, including after cancelled recommendations are withdrawn, HTTP 404 carries <c>error.code="not_found"</c> and <c>error.reason="pick_not_released"</c>. Branch on the reason and schedule one request using <c>Retry-After</c> or <c>error.retry_at</c> instead of polling. This advisory retry does not reveal an unauthorized game's release time.
    /// </para>
    /// <para>
    /// Final sporting scores are retained for resolved picks after the event is confirmed ended and both sides have verified scores. A result without a verified final stays unavailable; a win/loss outcome alone does not establish a sporting score. Existing sports_context fields and return calculations are unchanged.
    /// </para>
    /// <para>
    /// Withdrawn picks are excluded from current and dated recommendations, the archive, and its statistics, even after market settlement. The public ledger retains every published commitment under its original identity and proof bytes. Provider settlement still determines the recorded result. Request and response fields are unchanged.
    /// </para>
    /// </remarks>
    public Task<ApiV1PickOfTheDayResponse> GetPickOfTheDay(GetPickOfTheDayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/pick-of-the-day"),
            [],
            [],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1PickOfTheDayResponse>(),
            GetPickOfTheDayError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the Pick of the Day track record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1PickOfTheDayArchiveResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPickOfTheDayArchiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns published picks that have not been withdrawn, with their outcome, modeled return, unit score, closing-line value, and cumulative record. Resolved game details and results are public. For unauthorized unresolved selections, game identity, category, image, publication time, and backed facts are omitted; <c>required_tier</c> and <c>backed_side_locked</c> provide an upgrade action. Pro includes the designated free selection and the first four non-free selections in publication order, five in total. Max opens every available selection, up to twenty-five.
    /// <para>
    /// Stable <c>pick_id</c> values identify selections. Historical picks retain their original IDs, order, and proof bytes. <c>publication_order</c> describes presentation and <c>is_free_selection</c> records access designation; neither is a quality rating. New selections use a neutral presentation order, while standing selections retain their identity, slot, and release schedule.
    /// </para>
    /// <para>
    /// Each row carries measured CLV or the reason it was not measured. Coverage is the share of resolved picks published before kickoff that have measured CLV. A post-kickoff publication is <c>not_applicable</c>.
    /// </para>
    /// <para>
    /// Withdrawn recommendations are excluded from archive rows, daily counts, and all track-record statistics, including CLV, financial aggregates, and the cumulative series. Later market settlement does not restore them to the archive. The public ledger retains every published commitment under its original pick_id and proof bytes. Request and response fields are unchanged.
    /// </para>
    /// </remarks>
    public Task<ApiV1PickOfTheDayArchiveResponse> GetPickOfTheDayArchive(GetPickOfTheDayArchiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/pick-of-the-day/archive"),
            [],
            [],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1PickOfTheDayArchiveResponse>(),
            GetPickOfTheDayArchiveError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the Pick of the Day commitment ledger
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1PickOfTheDayLedgerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPickOfTheDayLedgerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the pre-game commitment for every published pick, so the public track record can be checked by someone who was not watching when the pick dropped.
    /// <para>
    /// One entry per (pick_date, pick_rank), ascending by pick_date then pick_rank, in one of three states. <c>sealed</c> is an unresolved pick: the hash, the algorithm, the seal instant, and nothing that states a side or a price. <c>opened</c> is a settled pick: the nonce and the exact canonical payload the hash was taken over. <c>uncommitted</c> is a pick with no commitment -- published before the scheme existed, or one that reached kickoff unsealed -- named rather than omitted.
    /// </para>
    /// <para>
    /// To verify an opened entry: serialize nothing. Take the bytes of the <c>payload</c> object exactly as received, append the <c>commitment_nonce</c> decoded from hex, and sha256 the result; it equals <c>commitment_hash</c>. The payload is canonical JSON -- keys sorted by UTF-8 byte value, no insignificant whitespace, decimals as strings at full stored precision, timestamps whole-second UTC with a literal Z -- and it is served byte for byte as it was hashed.
    /// </para>
    /// <para>
    /// This is a proof contract, not the archive's display contract: nothing here is formatted for rendering, so an entry changes only when the pick does. Unresolved ledger entries omit game identity and kickoff; sealed_at remains public commitment provenance. A commitment is never written after kickoff and never rewritten by an outcome correction; <c>resolved_at</c> moving under an unchanged <c>commitment_hash</c> is a corrected market re-mapping an already-settled pick.
    /// </para>
    /// <para>
    /// Withdrawal from current recommendations or the product archive does not remove a published ledger entry. The ledger retains every published commitment under its original identity and proof bytes; canonical market settlement still determines the recorded result.
    /// </para>
    /// </remarks>
    public Task<ApiV1PickOfTheDayLedgerResponse> GetPickOfTheDayLedger(GetPickOfTheDayLedgerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/pick-of-the-day/ledger"),
            [],
            [],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1PickOfTheDayLedgerResponse>(),
            GetPickOfTheDayLedgerError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read a pick proof by stable id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPickOfTheDayLedgerEntryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public read of one published pick by its stable decimal-string pick_id. Same proof gating, canonical bytes, ETag and integrity failures as the ledger. Invalid ids return 400; absent or unpublished picks return 404. Withdrawal from recommendations or the archive does not remove a published ledger entry.
    /// </remarks>
    public Task<ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry> GetPickOfTheDayLedgerEntry(GetPickOfTheDayLedgerEntryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/pick-of-the-day/ledger/{pick_id}"),
            [new TemplateParam("pick_id", request.PickId)],
            [],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry>(),
            GetPickOfTheDayLedgerEntryError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
