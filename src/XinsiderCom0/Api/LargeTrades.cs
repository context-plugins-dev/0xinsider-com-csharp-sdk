using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using XinsiderCom0.Core;
using XinsiderCom0.Core.Authentication;
using XinsiderCom0.Core.Exceptions;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Request;
using XinsiderCom0.Core.Response;
using XinsiderCom0.Errors;
using XinsiderCom0.Models;
using XinsiderCom0.Requests.LargeTrades;

namespace XinsiderCom0.Api;

/// <summary>
/// Recent and historical large trades.
/// </summary>
public sealed class LargeTrades
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LargeTrades(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get large trade by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LargeTradesResponseGetLargeTrade"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLargeTradeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one large trade by raw whale_alerts.id or the wt_-prefixed id emitted by list and history responses.
    /// </remarks>
    public Task<ApiV1LargeTradesResponseGetLargeTrade> GetLargeTrade(GetLargeTradeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/large-trades/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LargeTradesResponseGetLargeTrade>(),
            GetLargeTradeError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get whale trade by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1WhaleTradesResponseGetWhaleTrade"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWhaleTradeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one whale trade by raw whale_alerts.id or the wt_-prefixed id emitted by list and history responses. Deprecated alias of GET /api/v1/large-trades/{id}, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries <c>Deprecation: @1790132400</c> (RFC 9745, 2026-09-23T03:00:00Z) and a <c>Link</c> to the successor (<c>rel="successor-version"</c>) and to the versioning policy (<c>rel="deprecation"</c>). <c>Sunset: Mon, 01 Feb 2027 00:00:00 GMT</c> (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired.
    /// </remarks>
    public Task<ApiV1WhaleTradesResponseGetWhaleTrade> GetWhaleTrade(GetWhaleTradeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/whale-trades/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("If-None-Match", request.IfNoneMatch)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1WhaleTradesResponseGetWhaleTrade>(),
            GetWhaleTradeError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Page counterparty executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LargeTradesCounterpartiesExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLargeTradeCounterpartyExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a bounded execution page from the immutable snapshot emitted by large-trade detail. A stale or changed snapshot returns a cursor-expired error so clients restart from detail.
    /// </remarks>
    public Task<ApiV1LargeTradesCounterpartiesExecutionsResponse> ListLargeTradeCounterpartyExecutions(ListLargeTradeCounterpartyExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/large-trades/{id}/counterparties/executions"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("snapshot_id", request.SnapshotId),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("X-Query-Validation", request.XQueryValidation)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LargeTradesCounterpartiesExecutionsResponse>(),
            ListLargeTradeCounterpartyExecutionsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Page maker counterparties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LargeTradesCounterpartiesExecutionsMakersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLargeTradeCounterpartyMakersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a bounded maker-wallet page for one exact execution. Percentages keep the complete execution denominator across pages.
    /// </remarks>
    public Task<ApiV1LargeTradesCounterpartiesExecutionsMakersResponse> ListLargeTradeCounterpartyMakers(ListLargeTradeCounterpartyMakersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/large-trades/{id}/counterparties/executions/{execution_id}/makers"),
            [new TemplateParam("id", request.Id), new TemplateParam("execution_id", request.ExecutionId)],
            [
                new Param("snapshot_id", request.SnapshotId),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LargeTradesCounterpartiesExecutionsMakersResponse>(),
            ListLargeTradeCounterpartyMakersError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replay historical large trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LargeTradesHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLargeTradeHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns historical large trades from local whale_alerts rows, not request-time provider fetches. Filter by condition_id, trader, category, minimum grade, persisted suspicion, platform, and RFC3339 from/to windows. All filters are pushed into SQL before LIMIT, every request uses SQL-backed limit + 1 pagination, and results are ordered newest first by traded_at desc, id desc. Metadata exposes local_replay source and best_effort completeness. Returns trades on sports and esports markets only (#27430), across the whole archive: a stored trade on any other market is left out before LIMIT. POINT IN TIME: signal_score, trader.grade and the min_grade filter carry today's values on every row however old, so a backtest that selects by them selects wallets on what they did after the trade. The point-in-time fields are recorded_signal_score (from 2026-08-03T11:59Z; null before, and never backfilled, because the trader statistics it reads at insert were not kept for older rows) and trader.grade_at_trade with trader.grade_at_trade_status (from 2026-09-19T23:00Z; unknown before). CAPTURE RULES changed over the archive's life: rows before 2026-02-02 are sparse (at most a few hundred a month); from 2026-02-02 the floor was 3,000 USD (1.4% of rows through 2026-07-05 are smaller) and trades at any price were kept; from 2026-07-06 a trade is kept at 10,000 USD or more (1,000 USD in earnings markets) and only when priced below 0.97 (0.99 in earnings markets). Pass min_size=10000 for one size rule across the whole range; monthly row counts still follow the sports calendar. Until 2026-07-17 one match could be stored twice, once per wallet: from 2026-05-01 to 2026-07-17, 27.7% of rows at 10,000 USD or more share a transaction and market with another stored wallet, almost always a Yes buyer and a No buyer filled against each other. From 2026-07-18 a row is the taker's side only. Before 2026-05 the transaction hash is mostly absent, so the share cannot be measured there. From 2026-09-23 a fill must ALSO be at least 0.1% of its market's recorded traded volume, Polymarket's own share count, so a $10,000 print that lands in a market which has already traded tens of millions of shares is no longer kept; rows written before that date were not re-filtered. The response adds a top-level <c>data_quality</c> object beside <c>data</c>, grouping alert, trade, trader, ranking, market, and volume fields by their database writer. <c>whale_alerts.inserted_xid</c> is reported as unknown because it is a transaction identifier rather than a timestamp. Its stored clocks are part of the ETag; <c>meta</c> continues to hold transport cache facts.
    /// </remarks>
    public Task<ApiV1LargeTradesHistoryResponse> ListLargeTradeHistory(ListLargeTradeHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/large-trades/history"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("min_size", request.MinSize),
                new Param("condition_id", request.ConditionId),
                new Param("trader", request.Trader),
                new Param("category", request.Category),
                new Param("min_grade", request.MinGrade),
                new Param("suspicious_only", request.SuspiciousOnly),
                new Param("platform", request.Platform),
                new Param("from", request.From?.ToIso8601()),
                new Param("to", request.To?.ToIso8601()),
                new Param("min_market_volume_share", request.MinMarketVolumeShare),
                new Param("sort", request.Sort),
            ],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LargeTradesHistoryResponse>(),
            ListLargeTradeHistoryError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List large trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1LargeTradesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLargeTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns recent large trades with signal scoring and persisted suspicion facts. Filter by size, category, trader grade, or persisted suspicion. Filters are applied before pagination, and every request uses SQL-backed limit + 1 pagination so has_more and next_cursor reflect the filtered result set. Cursor-paginated, newest first. Market categories come from provider-backed market_canonical identity. Returns trades on sports and esports markets only (#27430): a trade on any other market is not listed, not counted toward has_more, and not returned by since. The response adds a top-level <c>data_quality</c> object beside <c>data</c>, grouping alert, trade, trader, ranking, market, and volume fields by their database writer. <c>whale_alerts.inserted_xid</c> is reported as unknown because it is a transaction identifier rather than a timestamp. Its stored clocks are part of the ETag; <c>meta</c> continues to hold transport cache facts. Pass since to poll for new trades: the answer holds only the trades recorded after the one you name, and with If-None-Match a poll that finds none is 304 with an empty body.
    /// </remarks>
    public Task<ApiV1LargeTradesResponse> ListLargeTrades(ListLargeTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/large-trades"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("min_size", request.MinSize),
                new Param("category", request.Category),
                new Param("min_grade", request.MinGrade),
                new Param("suspicious_only", request.SuspiciousOnly),
                new Param("min_market_volume_share", request.MinMarketVolumeShare),
                new Param("sort", request.Sort),
                new Param("since", request.Since),
            ],
            [new HeaderParam("If-None-Match", request.IfNoneMatch)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1LargeTradesResponse>(),
            ListLargeTradesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Page counterparty executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1WhaleTradesCounterpartiesExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWhaleTradeCounterpartyExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a bounded execution page from the immutable snapshot emitted by whale-trade detail. A stale or changed snapshot returns a cursor-expired error so clients restart from detail. Deprecated alias of GET /api/v1/large-trades/{id}/counterparties/executions, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries <c>Deprecation: @1790132400</c> (RFC 9745, 2026-09-23T03:00:00Z) and a <c>Link</c> to the successor (<c>rel="successor-version"</c>) and to the versioning policy (<c>rel="deprecation"</c>). <c>Sunset: Mon, 01 Feb 2027 00:00:00 GMT</c> (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired.
    /// </remarks>
    public Task<ApiV1WhaleTradesCounterpartiesExecutionsResponse> ListWhaleTradeCounterpartyExecutions(ListWhaleTradeCounterpartyExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/whale-trades/{id}/counterparties/executions"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("snapshot_id", request.SnapshotId),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [new HeaderParam("X-Query-Validation", request.XQueryValidation)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1WhaleTradesCounterpartiesExecutionsResponse>(),
            ListWhaleTradeCounterpartyExecutionsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Page maker counterparties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWhaleTradeCounterpartyMakersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a bounded maker-wallet page for one exact execution. Percentages keep the complete execution denominator across pages. Deprecated alias of GET /api/v1/large-trades/{id}/counterparties/executions/{execution_id}/makers, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries <c>Deprecation: @1790132400</c> (RFC 9745, 2026-09-23T03:00:00Z) and a <c>Link</c> to the successor (<c>rel="successor-version"</c>) and to the versioning policy (<c>rel="deprecation"</c>). <c>Sunset: Mon, 01 Feb 2027 00:00:00 GMT</c> (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired.
    /// </remarks>
    public Task<ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse> ListWhaleTradeCounterpartyMakers(ListWhaleTradeCounterpartyMakersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/whale-trades/{id}/counterparties/executions/{execution_id}/makers"),
            [new TemplateParam("id", request.Id), new TemplateParam("execution_id", request.ExecutionId)],
            [
                new Param("snapshot_id", request.SnapshotId),
                new Param("cursor", request.Cursor),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse>(),
            ListWhaleTradeCounterpartyMakersError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replay historical whale trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1WhaleTradesHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWhaleTradeHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns historical whale trades from local whale_alerts rows, not request-time provider fetches. Filter by condition_id, trader, category, minimum grade, persisted suspicion, platform, and RFC3339 from/to windows. All filters are pushed into SQL before LIMIT, every request uses SQL-backed limit + 1 pagination, and results are ordered newest first by traded_at desc, id desc. Metadata exposes local_replay source and best_effort completeness. Returns trades on sports and esports markets only (#27430), across the whole archive: a stored trade on any other market is left out before LIMIT. Deprecated alias of GET /api/v1/large-trades/history, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries <c>Deprecation: @1790132400</c> (RFC 9745, 2026-09-23T03:00:00Z) and a <c>Link</c> to the successor (<c>rel="successor-version"</c>) and to the versioning policy (<c>rel="deprecation"</c>). <c>Sunset: Mon, 01 Feb 2027 00:00:00 GMT</c> (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired. The response adds a top-level <c>data_quality</c> object beside <c>data</c>, grouping alert, trade, trader, ranking, market, and volume fields by their database writer. <c>whale_alerts.inserted_xid</c> is reported as unknown because it is a transaction identifier rather than a timestamp. Its stored clocks are part of the ETag; <c>meta</c> continues to hold transport cache facts.
    /// </remarks>
    public Task<ApiV1WhaleTradesHistoryResponse> ListWhaleTradeHistory(ListWhaleTradeHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/whale-trades/history"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("min_size", request.MinSize),
                new Param("condition_id", request.ConditionId),
                new Param("trader", request.Trader),
                new Param("category", request.Category),
                new Param("min_grade", request.MinGrade),
                new Param("suspicious_only", request.SuspiciousOnly),
                new Param("platform", request.Platform),
                new Param("from", request.From?.ToIso8601()),
                new Param("to", request.To?.ToIso8601()),
                new Param("min_market_volume_share", request.MinMarketVolumeShare),
                new Param("sort", request.Sort),
            ],
            [new HeaderParam("If-None-Match", request.IfNoneMatch)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1WhaleTradesHistoryResponse>(),
            ListWhaleTradeHistoryError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List whale trades
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1WhaleTradesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWhaleTradesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns recent large trades with signal scoring and persisted suspicion facts. Filter by size, category, trader grade, or persisted suspicion. Filters are applied before pagination, and every request uses SQL-backed limit + 1 pagination so has_more and next_cursor reflect the filtered result set. Cursor-paginated, newest first. Market categories come from provider-backed market_canonical identity. Returns trades on sports and esports markets only (#27430): a trade on any other market is not listed, not counted toward has_more, and not returned by since. Deprecated alias of GET /api/v1/large-trades, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries <c>Deprecation: @1790132400</c> (RFC 9745, 2026-09-23T03:00:00Z) and a <c>Link</c> to the successor (<c>rel="successor-version"</c>) and to the versioning policy (<c>rel="deprecation"</c>). <c>Sunset: Mon, 01 Feb 2027 00:00:00 GMT</c> (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired. The response adds a top-level <c>data_quality</c> object beside <c>data</c>, grouping alert, trade, trader, ranking, market, and volume fields by their database writer. <c>whale_alerts.inserted_xid</c> is reported as unknown because it is a transaction identifier rather than a timestamp. Its stored clocks are part of the ETag; <c>meta</c> continues to hold transport cache facts. Pass since to poll for new trades: the answer holds only the trades recorded after the one you name, and with If-None-Match a poll that finds none is 304 with an empty body.
    /// </remarks>
    public Task<ApiV1WhaleTradesResponse> ListWhaleTrades(ListWhaleTradesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/whale-trades"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("min_size", request.MinSize),
                new Param("category", request.Category),
                new Param("min_grade", request.MinGrade),
                new Param("suspicious_only", request.SuspiciousOnly),
                new Param("min_market_volume_share", request.MinMarketVolumeShare),
                new Param("sort", request.Sort),
                new Param("since", request.Since),
            ],
            [
                new HeaderParam("X-Query-Validation", request.XQueryValidation),
                new HeaderParam("If-None-Match", request.IfNoneMatch),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1WhaleTradesResponse>(),
            ListWhaleTradesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
