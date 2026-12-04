# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [XinsiderCom0Client](src/XinsiderCom0/XinsiderCom0Client.cs)

## Account

> Source: [Account](src/XinsiderCom0/Api/Account.cs)

<details>
<summary><code>Task&lt;AccountIdentity&gt; GetAccountIdentity(GetAccountIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns caller-owned account and credential IDs, credential validity, paid-data entitlement and approved scopes. Null scopes mean full legacy developer-key access. Valid credentials can use this control-plane diagnostic path after paid access lapses; data routes still require active paid access. OAuth grants and named integration keys need read scope. Does not return credentials, payment details or personal contact details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.GetAccountIdentity(new GetAccountIdentityRequest());
    // TODO: Handle 'response' of type AccountIdentity
}
catch (ApiException<GetAccountIdentityError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountIdentityRequest](src/XinsiderCom0/Requests/Account/GetAccountIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountIdentity](src/XinsiderCom0/Models/AccountIdentity.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetAccountIdentityError](src/XinsiderCom0/Errors/GetAccountIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Combos

> Source: [Combos](src/XinsiderCom0/Api/Combos.cs)

<details>
<summary><code>Task&lt;ComboResponse&gt; GetCombo(GetComboRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one Polymarket combo with its legs, conjunction result, all-time trade totals, newest 100 taker fills, lifecycle totals, and ingest coverage. Requires an active Pro or Max API key. Detail retains execution history above the listing price cap. A malformed combo ID returns 400; an unknown well-formed ID returns 404. A combo with a leg outside sports and esports returns 404 not_found with error.reason=market_out_of_scope (#27449). Null lifecycle or missing leg facts remain unknown.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Combos.GetCombo(new GetComboRequest { ConditionId = "some example string" });
    // TODO: Handle 'response' of type ComboResponse
}
catch (ApiException<GetComboError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetComboRequest](src/XinsiderCom0/Requests/Combos/GetComboRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ComboResponse](src/XinsiderCom0/Models/ComboResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetComboError](src/XinsiderCom0/Errors/GetComboError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CombosSummaryResponse&gt; GetCombosSummary(GetCombosSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the stored count of traded combos whose YES conjunction remains pending, with its computation timestamp. Sports and esports only (#27449): a combo with a leg outside them is not counted. Requires an active Pro or Max API key. The count is refreshed by the ingest owner at most every five minutes and cached for 60 seconds. A null live value is unknown, never zero.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Combos.GetCombosSummary(new GetCombosSummaryRequest());
    // TODO: Handle 'response' of type CombosSummaryResponse
}
catch (ApiException<GetCombosSummaryError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCombosSummaryRequest](src/XinsiderCom0/Requests/Combos/GetCombosSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CombosSummaryResponse](src/XinsiderCom0/Models/CombosSummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetCombosSummaryError](src/XinsiderCom0/Errors/GetCombosSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ComboFillsResponse&gt; ListComboFills(ListComboFillsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns live Polymarket combo taker fills with exact decimal-string economics, wallet identities, grades, legs, conjunction results, and ingest coverage. Requires an active Pro or Max API key. Listing includes executions with price at most 0.95; use combo detail for complete history. Sports and esports only (#27449): a fill is listed only when every leg of its combo is a sports or esports market; a combo with a leg on any other market never appears, and filters, page sizes and continuations apply after that exclusion. Recent ordering uses an exclusive cursor; largest and payout use offsets. Continuations are based on page fullness and may lead to an empty final page.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Combos.ListComboFills(new ListComboFillsRequest());
    // TODO: Handle 'response' of type ComboFillsResponse
}
catch (ApiException<ListComboFillsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComboFillsRequest](src/XinsiderCom0/Requests/Combos/ListComboFillsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ComboFillsResponse](src/XinsiderCom0/Models/ComboFillsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListComboFillsError](src/XinsiderCom0/Errors/ListComboFillsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Content

> Source: [Content](src/XinsiderCom0/Api/Content.cs)

<details>
<summary><code>Task&lt;ApiV1ContentSearchResponse&gt; SearchContent(SearchContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search 0xinsider editorial content by keyword. Returns backend-owned learn, glossary, comparison, research, and trading-strategy items with canonical URLs. Opaque ranking scores are not exposed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Content.SearchContent(new SearchContentRequest { Q = "some example string" });
    // TODO: Handle 'response' of type ApiV1ContentSearchResponse
}
catch (ApiException<SearchContentError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchContentRequest](src/XinsiderCom0/Requests/Content/SearchContentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ContentSearchResponse](src/XinsiderCom0/Models/ApiV1ContentSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[SearchContentError](src/XinsiderCom0/Errors/SearchContentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Events

> Source: [Events](src/XinsiderCom0/Api/Events.cs)

<details>
<summary><code>Task&lt;ApiV1EventsFeedSinceResponse&gt; GetEventReplaySince(GetEventReplaySinceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns durable public large-trade events strictly after an opaque cursor, in commit order: events are ordered by the position at which their write became visible to every reader (whale_alerts.inserted_xid), then by whale_alerts.id, and a page never reaches past the oldest write transaction still open when it was read. A trade whose id is lower than one already delivered but whose write finished later is therefore delivered on a later request instead of being skipped (#16180). This is a separate API-key contract from the browser/session /api/events/feed stream: browser-only and private alert, following, radar, and position patch events are excluded until they have a durable public outbox. Carries large trades on sports and esports markets only (#27430).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.GetEventReplaySince(new GetEventReplaySinceRequest());
    // TODO: Handle 'response' of type ApiV1EventsFeedSinceResponse
}
catch (ApiException<GetEventReplaySinceError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventReplaySinceRequest](src/XinsiderCom0/Requests/Events/GetEventReplaySinceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1EventsFeedSinceResponse](src/XinsiderCom0/Models/ApiV1EventsFeedSinceResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetEventReplaySinceError](src/XinsiderCom0/Errors/GetEventReplaySinceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Games

> Source: [Games](src/XinsiderCom0/Api/Games.cs)

<details>
<summary><code>Task&lt;ApiV1GamesResponseGetGame&gt; GetGame(GetGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The same game object GET /api/v1/games returns, for one event_slug, including soccer 1X2 home, draw and away market sides and draw_offered. The slug is the identity the live_sports_updated webhook pulse carries, so a receiver can read the full game straight from a pulse. A slug outside the published coverage returns 404, including a real Polymarket event in a sport this deployment does not serve; GET /api/v1/games names what is covered.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Games.GetGame(new GetGameRequest { EventSlug = "some example string" });
    // TODO: Handle 'response' of type ApiV1GamesResponseGetGame
}
catch (ApiException<GetGameError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGameRequest](src/XinsiderCom0/Requests/Games/GetGameRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1GamesResponseGetGame](src/XinsiderCom0/Models/ApiV1GamesResponseGetGame.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetGameError](src/XinsiderCom0/Errors/GetGameError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1GamesResponse&gt; ListGames(ListGamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One coherent game view per row: both sides with their provider ids and live scores, the UTC kickoff, the provider's own status, the esports series format, and every linked Polymarket market with its condition id and outcome token ids. Built from the same provider-first live and upcoming projections the site's sports boards use, so a request pays no provider fan-out of its own. Ordered by kickoff, then by event_slug; games whose kickoff the provider has not published sort last. coverage names the sports and leagues this deployment serves and any scope whose source was unavailable for the read, so an empty page is never ambiguous. A sport or status outside the published vocabulary returns an empty page rather than a 400. Carries the board's existing competitor-bound provider moneyline price state by default, with an observation clock and explicit incomplete or invalid state. It does not fetch another provider endpoint. Soccer 1X2 moneylines retain independent YES legs classified as home, draw and away; draw_offered is true when a classified draw leg is included. Sharp-money splits and holder identities remain on their own gated routes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Games.ListGames(new ListGamesRequest());
    // TODO: Handle 'response' of type ApiV1GamesResponse
}
catch (ApiException<ListGamesError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGamesRequest](src/XinsiderCom0/Requests/Games/ListGamesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1GamesResponse](src/XinsiderCom0/Models/ApiV1GamesResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListGamesError](src/XinsiderCom0/Errors/ListGamesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InsiderRadar

> Source: [InsiderRadar](src/XinsiderCom0/Api/InsiderRadar.cs)

<details>
<summary><code>Task&lt;ApiV1InsiderRadarResponseGetInsiderRadarFlag&gt; GetInsiderRadarFlag(GetInsiderRadarFlagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated alias of GET /api/v1/suspicious-trades/{id} (2026-09-23), kept live until its sunset on 2027-02-01 (#29351); responses carry Deprecation, Sunset and a Link rel="successor-version" to it, and from that date the path answers 410 Gone with error.code endpoint_retired. The envelope keeps object: radar_flag, so an integration that branches on it keeps working here. Returns one suspicious-trading radar flag by raw whale_alerts.id or the rf_-prefixed id emitted by list responses. A flag on a market outside sports and esports returns 404 not_found with error.reason=market_out_of_scope (#27305); stop requesting it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsiderRadar.GetInsiderRadarFlag(new GetInsiderRadarFlagRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1InsiderRadarResponseGetInsiderRadarFlag
}
catch (ApiException<GetInsiderRadarFlagError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInsiderRadarFlagRequest](src/XinsiderCom0/Requests/InsiderRadar/GetInsiderRadarFlagRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1InsiderRadarResponseGetInsiderRadarFlag](src/XinsiderCom0/Models/ApiV1InsiderRadarResponseGetInsiderRadarFlag.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetInsiderRadarFlagError](src/XinsiderCom0/Errors/GetInsiderRadarFlagError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1InsiderRadarResponse&gt; ListInsiderRadar(ListInsiderRadarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated alias of GET /api/v1/suspicious-trades (2026-09-23), kept live until its sunset on 2027-02-01 (#29351); responses carry Deprecation, Sunset and a Link rel="successor-version" to it, and from that date the path answers 410 Gone with error.code endpoint_retired. Stored trades whose recorded suspicion score meets the live flag threshold. Evidence contains the scorer's stored signals. Cursor-paginated by suspicion score. mode=live (default) uses fresh cached pages; mode=stable pins pagination to one published scoring generation and returns cursor_expired when scores or filters change. Sports and esports markets only (#27305): a flag on a market outside product scope is not listed, and the detail route answers it 404 not_found with error.reason=market_out_of_scope.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsiderRadar.ListInsiderRadar(new ListInsiderRadarRequest());
    // TODO: Handle 'response' of type ApiV1InsiderRadarResponse
}
catch (ApiException<ListInsiderRadarError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInsiderRadarRequest](src/XinsiderCom0/Requests/InsiderRadar/ListInsiderRadarRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1InsiderRadarResponse](src/XinsiderCom0/Models/ApiV1InsiderRadarResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListInsiderRadarError](src/XinsiderCom0/Errors/ListInsiderRadarError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LargePositions

> Source: [LargePositions](src/XinsiderCom0/Api/LargePositions.cs)

<details>
<summary><code>Task&lt;ApiV1LargePositionsResponse&gt; ListLargePositions(ListLargePositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the largest current open positions from graded traders, value-descending, with opaque cursor pagination. This is a change-detection feed, not a holder list: a row needs a current value of at least 50,000 USD and a live detection in the last 24 hours, so a wallet that holds a market without moving is not listed. For every graded holder of one market use GET /api/v1/market/{condition_id}/holders. Polymarket-only by design: the large-positions scanner filters platform = 'polymarket' (backend/crates/large-positions/src/scanner.rs), so only Polymarket rows are scanned and an unknown condition_id filter returns an empty list (never fabricated rows). Sports and esports markets only (#27305): a position on a market outside product scope is not listed; a condition_id naming one returns 404 not_found with error.reason=market_out_of_scope, and a category outside sports and esports returns 400 bad_request with param=category. The teaser cap that the internal product UI applies to anonymous viewers does not apply here: the API key already proves an active Pro subscription (wire tier `insider`), so authed API callers get full access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargePositions.ListLargePositions(new ListLargePositionsRequest());
    // TODO: Handle 'response' of type ApiV1LargePositionsResponse
}
catch (ApiException<ListLargePositionsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLargePositionsRequest](src/XinsiderCom0/Requests/LargePositions/ListLargePositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LargePositionsResponse](src/XinsiderCom0/Models/ApiV1LargePositionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListLargePositionsError](src/XinsiderCom0/Errors/ListLargePositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LargeTrades

> Source: [LargeTrades](src/XinsiderCom0/Api/LargeTrades.cs)

<details>
<summary><code>Task&lt;ApiV1LargeTradesResponseGetLargeTrade&gt; GetLargeTrade(GetLargeTradeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one large trade by raw whale_alerts.id or the wt_-prefixed id emitted by list and history responses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.GetLargeTrade(new GetLargeTradeRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ApiV1LargeTradesResponseGetLargeTrade
}
catch (ApiException<GetLargeTradeError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLargeTradeRequest](src/XinsiderCom0/Requests/LargeTrades/GetLargeTradeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LargeTradesResponseGetLargeTrade](src/XinsiderCom0/Models/ApiV1LargeTradesResponseGetLargeTrade.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetLargeTradeError](src/XinsiderCom0/Errors/GetLargeTradeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WhaleTradesResponseGetWhaleTrade&gt; GetWhaleTrade(GetWhaleTradeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one whale trade by raw whale_alerts.id or the wt_-prefixed id emitted by list and history responses. Deprecated alias of GET /api/v1/large-trades/{id}, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries `Deprecation: @1790132400` (RFC 9745, 2026-09-23T03:00:00Z) and a `Link` to the successor (`rel="successor-version"`) and to the versioning policy (`rel="deprecation"`). `Sunset: Mon, 01 Feb 2027 00:00:00 GMT` (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.GetWhaleTrade(new GetWhaleTradeRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ApiV1WhaleTradesResponseGetWhaleTrade
}
catch (ApiException<GetWhaleTradeError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWhaleTradeRequest](src/XinsiderCom0/Requests/LargeTrades/GetWhaleTradeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WhaleTradesResponseGetWhaleTrade](src/XinsiderCom0/Models/ApiV1WhaleTradesResponseGetWhaleTrade.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetWhaleTradeError](src/XinsiderCom0/Errors/GetWhaleTradeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LargeTradesCounterpartiesExecutionsResponse&gt; ListLargeTradeCounterpartyExecutions(ListLargeTradeCounterpartyExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a bounded execution page from the immutable snapshot emitted by large-trade detail. A stale or changed snapshot returns a cursor-expired error so clients restart from detail.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.ListLargeTradeCounterpartyExecutions(
        new ListLargeTradeCounterpartyExecutionsRequest
        {
            Id = "some example string",
            SnapshotId = "some example string",
        });
    // TODO: Handle 'response' of type ApiV1LargeTradesCounterpartiesExecutionsResponse
}
catch (ApiException<ListLargeTradeCounterpartyExecutionsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLargeTradeCounterpartyExecutionsRequest](src/XinsiderCom0/Requests/LargeTrades/ListLargeTradeCounterpartyExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LargeTradesCounterpartiesExecutionsResponse](src/XinsiderCom0/Models/ApiV1LargeTradesCounterpartiesExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListLargeTradeCounterpartyExecutionsError](src/XinsiderCom0/Errors/ListLargeTradeCounterpartyExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LargeTradesCounterpartiesExecutionsMakersResponse&gt; ListLargeTradeCounterpartyMakers(ListLargeTradeCounterpartyMakersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a bounded maker-wallet page for one exact execution. Percentages keep the complete execution denominator across pages.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.ListLargeTradeCounterpartyMakers(new ListLargeTradeCounterpartyMakersRequest
    {
        Id = "some example string",
        ExecutionId = "some example string",
        SnapshotId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1LargeTradesCounterpartiesExecutionsMakersResponse
}
catch (ApiException<ListLargeTradeCounterpartyMakersError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLargeTradeCounterpartyMakersRequest](src/XinsiderCom0/Requests/LargeTrades/ListLargeTradeCounterpartyMakersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LargeTradesCounterpartiesExecutionsMakersResponse](src/XinsiderCom0/Models/ApiV1LargeTradesCounterpartiesExecutionsMakersResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListLargeTradeCounterpartyMakersError](src/XinsiderCom0/Errors/ListLargeTradeCounterpartyMakersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LargeTradesHistoryResponse&gt; ListLargeTradeHistory(ListLargeTradeHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns historical large trades from local whale_alerts rows, not request-time provider fetches. Filter by condition_id, trader, category, minimum grade, persisted suspicion, platform, and RFC3339 from/to windows. All filters are pushed into SQL before LIMIT, every request uses SQL-backed limit + 1 pagination, and results are ordered newest first by traded_at desc, id desc. Metadata exposes local_replay source and best_effort completeness. Returns trades on sports and esports markets only (#27430), across the whole archive: a stored trade on any other market is left out before LIMIT. POINT IN TIME: signal_score, trader.grade and the min_grade filter carry today's values on every row however old, so a backtest that selects by them selects wallets on what they did after the trade. The point-in-time fields are recorded_signal_score (from 2026-08-03T11:59Z; null before, and never backfilled, because the trader statistics it reads at insert were not kept for older rows) and trader.grade_at_trade with trader.grade_at_trade_status (from 2026-09-19T23:00Z; unknown before). CAPTURE RULES changed over the archive's life: rows before 2026-02-02 are sparse (at most a few hundred a month); from 2026-02-02 the floor was 3,000 USD (1.4% of rows through 2026-07-05 are smaller) and trades at any price were kept; from 2026-07-06 a trade is kept at 10,000 USD or more (1,000 USD in earnings markets) and only when priced below 0.97 (0.99 in earnings markets). Pass min_size=10000 for one size rule across the whole range; monthly row counts still follow the sports calendar. Until 2026-07-17 one match could be stored twice, once per wallet: from 2026-05-01 to 2026-07-17, 27.7% of rows at 10,000 USD or more share a transaction and market with another stored wallet, almost always a Yes buyer and a No buyer filled against each other. From 2026-07-18 a row is the taker's side only. Before 2026-05 the transaction hash is mostly absent, so the share cannot be measured there. From 2026-09-23 a fill must ALSO be at least 0.1% of its market's recorded traded volume, Polymarket's own share count, so a $10,000 print that lands in a market which has already traded tens of millions of shares is no longer kept; rows written before that date were not re-filtered. The response adds a top-level `data_quality` object beside `data`, grouping alert, trade, trader, ranking, market, and volume fields by their database writer. `whale_alerts.inserted_xid` is reported as unknown because it is a transaction identifier rather than a timestamp. Its stored clocks are part of the ETag; `meta` continues to hold transport cache facts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.ListLargeTradeHistory(new ListLargeTradeHistoryRequest());
    // TODO: Handle 'response' of type ApiV1LargeTradesHistoryResponse
}
catch (ApiException<ListLargeTradeHistoryError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLargeTradeHistoryRequest](src/XinsiderCom0/Requests/LargeTrades/ListLargeTradeHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LargeTradesHistoryResponse](src/XinsiderCom0/Models/ApiV1LargeTradesHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListLargeTradeHistoryError](src/XinsiderCom0/Errors/ListLargeTradeHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LargeTradesResponse&gt; ListLargeTrades(ListLargeTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns recent large trades with signal scoring and persisted suspicion facts. Filter by size, category, trader grade, or persisted suspicion. Filters are applied before pagination, and every request uses SQL-backed limit + 1 pagination so has_more and next_cursor reflect the filtered result set. Cursor-paginated, newest first. Market categories come from provider-backed market_canonical identity. Returns trades on sports and esports markets only (#27430): a trade on any other market is not listed, not counted toward has_more, and not returned by since. The response adds a top-level `data_quality` object beside `data`, grouping alert, trade, trader, ranking, market, and volume fields by their database writer. `whale_alerts.inserted_xid` is reported as unknown because it is a transaction identifier rather than a timestamp. Its stored clocks are part of the ETag; `meta` continues to hold transport cache facts. Pass since to poll for new trades: the answer holds only the trades recorded after the one you name, and with If-None-Match a poll that finds none is 304 with an empty body.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.ListLargeTrades(new ListLargeTradesRequest());
    // TODO: Handle 'response' of type ApiV1LargeTradesResponse
}
catch (ApiException<ListLargeTradesError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLargeTradesRequest](src/XinsiderCom0/Requests/LargeTrades/ListLargeTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LargeTradesResponse](src/XinsiderCom0/Models/ApiV1LargeTradesResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListLargeTradesError](src/XinsiderCom0/Errors/ListLargeTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WhaleTradesCounterpartiesExecutionsResponse&gt; ListWhaleTradeCounterpartyExecutions(ListWhaleTradeCounterpartyExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a bounded execution page from the immutable snapshot emitted by whale-trade detail. A stale or changed snapshot returns a cursor-expired error so clients restart from detail. Deprecated alias of GET /api/v1/large-trades/{id}/counterparties/executions, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries `Deprecation: @1790132400` (RFC 9745, 2026-09-23T03:00:00Z) and a `Link` to the successor (`rel="successor-version"`) and to the versioning policy (`rel="deprecation"`). `Sunset: Mon, 01 Feb 2027 00:00:00 GMT` (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.ListWhaleTradeCounterpartyExecutions(
        new ListWhaleTradeCounterpartyExecutionsRequest
        {
            Id = "some example string",
            SnapshotId = "some example string",
        });
    // TODO: Handle 'response' of type ApiV1WhaleTradesCounterpartiesExecutionsResponse
}
catch (ApiException<ListWhaleTradeCounterpartyExecutionsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWhaleTradeCounterpartyExecutionsRequest](src/XinsiderCom0/Requests/LargeTrades/ListWhaleTradeCounterpartyExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WhaleTradesCounterpartiesExecutionsResponse](src/XinsiderCom0/Models/ApiV1WhaleTradesCounterpartiesExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListWhaleTradeCounterpartyExecutionsError](src/XinsiderCom0/Errors/ListWhaleTradeCounterpartyExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse&gt; ListWhaleTradeCounterpartyMakers(ListWhaleTradeCounterpartyMakersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a bounded maker-wallet page for one exact execution. Percentages keep the complete execution denominator across pages. Deprecated alias of GET /api/v1/large-trades/{id}/counterparties/executions/{execution_id}/makers, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries `Deprecation: @1790132400` (RFC 9745, 2026-09-23T03:00:00Z) and a `Link` to the successor (`rel="successor-version"`) and to the versioning policy (`rel="deprecation"`). `Sunset: Mon, 01 Feb 2027 00:00:00 GMT` (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.ListWhaleTradeCounterpartyMakers(new ListWhaleTradeCounterpartyMakersRequest
    {
        Id = "some example string",
        ExecutionId = "some example string",
        SnapshotId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse
}
catch (ApiException<ListWhaleTradeCounterpartyMakersError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWhaleTradeCounterpartyMakersRequest](src/XinsiderCom0/Requests/LargeTrades/ListWhaleTradeCounterpartyMakersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse](src/XinsiderCom0/Models/ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListWhaleTradeCounterpartyMakersError](src/XinsiderCom0/Errors/ListWhaleTradeCounterpartyMakersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WhaleTradesHistoryResponse&gt; ListWhaleTradeHistory(ListWhaleTradeHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns historical whale trades from local whale_alerts rows, not request-time provider fetches. Filter by condition_id, trader, category, minimum grade, persisted suspicion, platform, and RFC3339 from/to windows. All filters are pushed into SQL before LIMIT, every request uses SQL-backed limit + 1 pagination, and results are ordered newest first by traded_at desc, id desc. Metadata exposes local_replay source and best_effort completeness. Returns trades on sports and esports markets only (#27430), across the whole archive: a stored trade on any other market is left out before LIMIT. Deprecated alias of GET /api/v1/large-trades/history, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries `Deprecation: @1790132400` (RFC 9745, 2026-09-23T03:00:00Z) and a `Link` to the successor (`rel="successor-version"`) and to the versioning policy (`rel="deprecation"`). `Sunset: Mon, 01 Feb 2027 00:00:00 GMT` (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired. The response adds a top-level `data_quality` object beside `data`, grouping alert, trade, trader, ranking, market, and volume fields by their database writer. `whale_alerts.inserted_xid` is reported as unknown because it is a transaction identifier rather than a timestamp. Its stored clocks are part of the ETag; `meta` continues to hold transport cache facts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.ListWhaleTradeHistory(new ListWhaleTradeHistoryRequest());
    // TODO: Handle 'response' of type ApiV1WhaleTradesHistoryResponse
}
catch (ApiException<ListWhaleTradeHistoryError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWhaleTradeHistoryRequest](src/XinsiderCom0/Requests/LargeTrades/ListWhaleTradeHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WhaleTradesHistoryResponse](src/XinsiderCom0/Models/ApiV1WhaleTradesHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListWhaleTradeHistoryError](src/XinsiderCom0/Errors/ListWhaleTradeHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WhaleTradesResponse&gt; ListWhaleTrades(ListWhaleTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns recent large trades with signal scoring and persisted suspicion facts. Filter by size, category, trader grade, or persisted suspicion. Filters are applied before pagination, and every request uses SQL-backed limit + 1 pagination so has_more and next_cursor reflect the filtered result set. Cursor-paginated, newest first. Market categories come from provider-backed market_canonical identity. Returns trades on sports and esports markets only (#27430): a trade on any other market is not listed, not counted toward has_more, and not returned by since. Deprecated alias of GET /api/v1/large-trades, kept live until its sunset on 2027-02-01 (#16304, #29351); every response carries `Deprecation: @1790132400` (RFC 9745, 2026-09-23T03:00:00Z) and a `Link` to the successor (`rel="successor-version"`) and to the versioning policy (`rel="deprecation"`). `Sunset: Mon, 01 Feb 2027 00:00:00 GMT` (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired. The response adds a top-level `data_quality` object beside `data`, grouping alert, trade, trader, ranking, market, and volume fields by their database writer. `whale_alerts.inserted_xid` is reported as unknown because it is a transaction identifier rather than a timestamp. Its stored clocks are part of the ETag; `meta` continues to hold transport cache facts. Pass since to poll for new trades: the answer holds only the trades recorded after the one you name, and with If-None-Match a poll that finds none is 304 with an empty body.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LargeTrades.ListWhaleTrades(new ListWhaleTradesRequest());
    // TODO: Handle 'response' of type ApiV1WhaleTradesResponse
}
catch (ApiException<ListWhaleTradesError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWhaleTradesRequest](src/XinsiderCom0/Requests/LargeTrades/ListWhaleTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WhaleTradesResponse](src/XinsiderCom0/Models/ApiV1WhaleTradesResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListWhaleTradesError](src/XinsiderCom0/Errors/ListWhaleTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Leaderboard

> Source: [Leaderboard](src/XinsiderCom0/Api/Leaderboard.cs)

<details>
<summary><code>Task&lt;ApiV1LeaderboardResponse&gt; ListLeaderboard(ListLeaderboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns ranked traders (grades S/A/B) sorted by score descending. Supports cursor pagination and optional category/strategy filters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Leaderboard.ListLeaderboard(new ListLeaderboardRequest());
    // TODO: Handle 'response' of type ApiV1LeaderboardResponse
}
catch (ApiException<ListLeaderboardError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLeaderboardRequest](src/XinsiderCom0/Requests/Leaderboard/ListLeaderboardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LeaderboardResponse](src/XinsiderCom0/Models/ApiV1LeaderboardResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListLeaderboardError](src/XinsiderCom0/Errors/ListLeaderboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1LeaderboardTrendingResponse&gt; ListTrendingWallets(ListTrendingWalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns wallets ranked by Polymarket weekly/monthly P&L (Polymarket-only discovery), with opaque page-cursor pagination. trending_pnl_usd and the by-PNL row order come from Polymarket's canonical leaderboard (data-api.polymarket.com/v2/leaderboard?time_period=week|month&sort_by=PNL), not a locally summed realized-leaf total. Each row also carries window volume, distinct markets, grade, hot-streak tier, and daily_pnl_series: the wallet's sports and esports realized P&L on each UTC day of the window, with daily_pnl_series_status ready or pending (pending: the series is empty and never means zero). It leaves out non-sports markets, so it does not sum to trending_pnl_usd. The response comes from a retained Redis board: meta.cached is true, and meta.cache_age_s reports the original board age when known (omitted when unknown). A backend read of a board at least 120 seconds old attempts a detached refresh; after a quiet spell a product board may be up to a day old. HTTP freshness ends at 120 seconds; max-age plus stale-while-revalidate cannot exceed the remaining original retention. Unknown age grants no cache window. A true cold read returns 503 (warming, retry-after), never a fabricated ranking. Polymarket-only: the read model filters platform = 'polymarket'. Cursors are bound to the effective limit, window and ranked-board generation; a changed board or request scope returns 400 with error.reason=cursor_expired, and legacy page-only cursors must restart from page one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Leaderboard.ListTrendingWallets(new ListTrendingWalletsRequest());
    // TODO: Handle 'response' of type ApiV1LeaderboardTrendingResponse
}
catch (ApiException<ListTrendingWalletsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTrendingWalletsRequest](src/XinsiderCom0/Requests/Leaderboard/ListTrendingWalletsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1LeaderboardTrendingResponse](src/XinsiderCom0/Models/ApiV1LeaderboardTrendingResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListTrendingWalletsError](src/XinsiderCom0/Errors/ListTrendingWalletsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Mcp

> Source: [Mcp](src/XinsiderCom0/Api/Mcp.cs)

<details>
<summary><code>Task&lt;ApiV1McpResponse&gt; CreateMcpJsonRpcResponse(CreateMcpJsonRpcResponseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Model Context Protocol (MCP) Streamable HTTP transport. Accepts one JSON-RPC 2.0 request or notification. ID-bearing initialize, ping, tools/list, and tools/call requests receive one same-ID JSON-RPC response. ID-less ping, notifications/initialized, and notifications/cancelled receive HTTP 202 with no body; other ID-less methods and unsolicited response messages receive HTTP 400 with no body. Unknown cancellation IDs are ignored; cancellation does not stop running tool work. Only tools/call is counted against the per-minute request budget, the monthly quota and pay-as-you-go usage; every other message, with or without a key, spends none of them and reports the per-IP budget in RateLimit-* (since 2026-10-18). Remote MCP exposes 55 read-only tools for public V1 read operations: get_leaderboard, get_trader, batch_get_traders, get_large_trades, get_large_trade, get_large_trades_history, get_whale_trades, get_whale_trade, get_whale_trades_history, get_edge_hunter, list_games, get_game, get_market_flow, batch_get_market_flow, get_market_intel, batch_get_market_intel, get_sharp_money_flows, get_smart_money_flows, get_market_snapshot, get_suspicious_trades, get_suspicious_trade, get_insider_radar, get_insider_radar_flag, get_positions, get_position_timeline, get_position_timeline_by_id, search_markets, search_content, explore_markets, get_event_replay_since, list_webhooks, get_webhook, get_daily_report_snapshot, get_weekly_report_snapshot, get_monthly_report_snapshot, get_report, get_trader_export_snapshot, get_coverage, get_platforms, get_large_positions, get_trending_wallets, get_trader_pnl, get_pick_of_the_day, get_pick_of_the_day_ledger_entry, get_pick_of_the_day_archive, get_trader_context, get_trader_categories, get_trader_grade_at, get_market_holders, get_market_candles, get_combo_fills, get_combos_summary, get_combo, get_large_trade_counterparty_executions, get_large_trade_counterparty_makers. Webhook create/update/delete/verify/rotate operations are intentionally not exposed as remote MCP tools. The remote endpoint advertises tools only; it does not implement resources/list, resources/read, prompts/list, or prompts/get. Each tool dispatches to the matching /api/v1/* handler in-process so auth, rate limits, and payload shape match. initialize, notifications/initialized, ping and tools/list answer without a credential; tools/call (and any GET) need Authorization: Bearer with an OAuth 2.1 access token (see the oauth2 security scheme; a tool outside the token's scopes returns isError) or an API key, and without one answer HTTP 401 with a WWW-Authenticate challenge whose resource_metadata names the RFC 9728 document at /.well-known/oauth-protected-resource/api/v1/mcp. A key in a ?token= query parameter is rejected on every authenticated route (the public routes ignore it) with 401 invalid_api_key and error.reason api_key_in_query, because URLs land in shell history, browser history, and logs; a client that can only take a URL can run the @0xinsider/mcp stdio package. Mcp-Session-Id is minted on initialize and echoed on every response. Origin header, when present, is validated against the 0xinsider + localhost allowlist. tools/call arguments are validated against the tool's advertised inputSchema before anything runs: a non-object, an unknown key, a wrong type, an out-of-range number, a value outside an enum or an argument combination outside a oneOf answers a tool result with isError true whose text names the field, never a query built from the arguments that fit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mcp.CreateMcpJsonRpcResponse(new CreateMcpJsonRpcResponseRequest
    {
        Body = new ApiV1McpRequest { Method = Method.Initialize },
    });
    // TODO: Handle 'response' of type ApiV1McpResponse
}
catch (ApiException<CreateMcpJsonRpcResponseError> ex)
{
    if (ex.Error.TryGetMcpJsonRpcError(out var error))
    {
        // TODO: Handle 'error' of type McpJsonRpcError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMcpJsonRpcResponseRequest](src/XinsiderCom0/Requests/Mcp/CreateMcpJsonRpcResponseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1McpResponse](src/XinsiderCom0/Models/ApiV1McpResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[CreateMcpJsonRpcResponseError](src/XinsiderCom0/Errors/CreateMcpJsonRpcResponseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task OpenMcpEventStream(OpenMcpEventStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The MCP Streamable HTTP transport lets a client GET the endpoint to open a server-to-client text/event-stream, and lets the server answer 405 Method Not Allowed when it offers no such stream. This server sends no notifications, so an authenticated GET answers 405 with Allow: POST, a JSON-RPC error body (code -32004) and X-Mcp-Error-Code: -32004; a conforming client (the reference @modelcontextprotocol/sdk included) reads the 405 as no stream here and does not retry. Without a credential the GET answers 401 with the WWW-Authenticate challenge naming /.well-known/oauth-protected-resource/api/v1/mcp, which is where a client that has only run the public handshake learns to start the OAuth flow. Until 2026-09-22 an authenticated GET answered 200 text/event-stream and closed the body at once, which conforming clients reconnected to every second. Every JSON-RPC request goes over POST. Since 2026-10-18 the authenticated 405 spends no per-minute request, monthly quota or pay-as-you-go usage, and reports the per-IP budget in RateLimit-*.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Mcp.OpenMcpEventStream(new OpenMcpEventStreamRequest());
}
catch (ApiException<OpenMcpEventStreamError> ex)
{
    if (ex.Error.TryGetApiError0XinsiderComMcpApi(out var error))
    {
        // TODO: Handle 'error' of type ApiError0XinsiderComMcpApi
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpenMcpEventStreamRequest](src/XinsiderCom0/Requests/Mcp/OpenMcpEventStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[OpenMcpEventStreamError](src/XinsiderCom0/Errors/OpenMcpEventStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Markets

> Source: [Markets](src/XinsiderCom0/Api/Markets.cs)

<details>
<summary><code>Task&lt;ApiV1MarketsFlowBatchResponse&gt; BatchGetMarketFlow(BatchGetMarketFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns each market's flow and top positions for 1-25 raw provider condition_id values. Results preserve request order, duplicate inputs return duplicate rows, and each item is charged one batch item unit before execution. Do not pass prefixed mkt_ IDs; use market.condition_id from search or explore.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.BatchGetMarketFlow(new BatchGetMarketFlowRequest
    {
        Body = new ApiV1MarketsFlowBatchRequest
        {
            ConditionIds = ["0x1234567890abcdef"],
            Timeframe = TimeframeVariantByfwzh._24H,
        },
    });
    // TODO: Handle 'response' of type ApiV1MarketsFlowBatchResponse
}
catch (ApiException<BatchGetMarketFlowError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetMarketFlowRequest](src/XinsiderCom0/Requests/Markets/BatchGetMarketFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketsFlowBatchResponse](src/XinsiderCom0/Models/ApiV1MarketsFlowBatchResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[BatchGetMarketFlowError](src/XinsiderCom0/Errors/BatchGetMarketFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketsIntelBatchResponse&gt; BatchGetMarketIntel(BatchGetMarketIntelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated since #16312: use POST /api/v1/markets/flow/batch, which returns the same items under object market_flow_batch. This path stays live until its sunset on 2027-02-01 (#29351), keeps object market_intel_batch, and answers with Deprecation, Sunset and successor Link headers; from that date it answers 410 Gone with error.code endpoint_retired. Returns each market's flow and top positions for 1-25 raw provider condition_id values. Results preserve request order, duplicate inputs return duplicate rows, and each item is charged one batch item unit before execution. Do not pass prefixed mkt_ IDs; use market.condition_id from search or explore.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.BatchGetMarketIntel(new BatchGetMarketIntelRequest
    {
        Body = new ApiV1MarketsIntelBatchRequest
        {
            ConditionIds = ["0x1234567890abcdef"],
            Timeframe = TimeframeVariantByfwzh._24H,
        },
    });
    // TODO: Handle 'response' of type ApiV1MarketsIntelBatchResponse
}
catch (ApiException<BatchGetMarketIntelError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetMarketIntelRequest](src/XinsiderCom0/Requests/Markets/BatchGetMarketIntelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketsIntelBatchResponse](src/XinsiderCom0/Models/ApiV1MarketsIntelBatchResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[BatchGetMarketIntelError](src/XinsiderCom0/Errors/BatchGetMarketIntelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketsExploreResponse&gt; ExploreMarkets(ExploreMarketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Browse whale-active titled markets with category, platform, status, and keyword filters. Explore is Polymarket-only: the platform parameter is accepted for backward-compatibility but every request returns Polymarket markets. Paginates visible discovery entries rather than raw market rows, returns live category/platform facets alongside grouped event clusters or standalone markets, and includes total on the first page only. Each grouped event contains at most 12 markets, retaining the selected representative within that cap. Categories come straight from provider metadata (Polymarket Gamma) and facets are flat value/label/count rows. Returns sports and esports markets only (#27411).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.ExploreMarkets(new ExploreMarketsRequest());
    // TODO: Handle 'response' of type ApiV1MarketsExploreResponse
}
catch (ApiException<ExploreMarketsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExploreMarketsRequest](src/XinsiderCom0/Requests/Markets/ExploreMarketsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketsExploreResponse](src/XinsiderCom0/Models/ApiV1MarketsExploreResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ExploreMarketsError](src/XinsiderCom0/Errors/ExploreMarketsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1EdgeHunterResponse&gt; GetEdgeHunter(GetEdgeHunterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Max-only canonical Edge Hunter API with board, signals and observations views. An active Pro credential receives 403 forbidden with reason max_plan_required. Default board admission and ordering remain compatible: B grade floor, 30-row cap, 48-hour kickoff horizon, full Max projection and both current outcome quotes. Board outcomes include nullable token_id; the full signal includes nullable backed token_id, ranked_at copied from the frozen signal_created_at, and the existing aggregate category_skill evidence. Quote ts/validated_at and metadata_updated_at retain their separate meanings; none is wallet entry cost. Board quotes read verified display-price and websocket caches only, with no inline provider request or request-triggered REST refresh. Uncached outcomes remain null; retained quotes keep their original observation clock and existing retention bound. Board category, min_grade and limit are configurable; horizon clamps 1..48 and cap clamps 1..30. total counts selected admitted rows before the cap. Signals exposes full ranked records and category-skill/source evidence with default B grade floor, 12-hour horizon (clamp 1..48), page limit 20 (clamp 1..100) and cursor. Observations requires wider_holder, in_play or emerging_pile and retains full records, verified token IDs, midpoint price marks, holder/provider/directional clocks, snapshot_as_of, degraded, degradation_reasons, coverage and source-generation/category funnel evidence. Required degradation_reasons records each operational cause with canonical sport or null for generation-wide evidence, and is empty only for a healthy generation. For sports and esports reads, the first four coverage counts stay global across cohort/category/selectors; selected_observations counts matching rows before pagination and returned_observations equals data.length. An unmappable legacy category retains its zero-work empty generation with all coverage counts zero and no degradation reasons, without reading the all-sports cache. Intentional capacity_limited input, the one-page holder bound (holder_scan_complete=false, counted in coverage.incomplete_holder_markets) and board_upcoming_status=not_configured do not by themselves degrade a generation. Reconciled terminals prove accounting, not complete holder coverage. Observation horizon stays 48 hours with 12-hour in-play kickoff lookback and 30-second live snapshot ceiling. In-play additionally requires a coherent nonfuture original live-source clock no older than 30 seconds at publication and every served reuse; compute and missed-pass grace never renew that clock. Provider-confirmed live membership is observed independently of rendered scores, quotes and holder enrichment. UI refresh-marker expiry or score invalidation alone does not invalidate a separately observed provider membership. Explicit provider-source invalidation or an invalid, incomplete, future, expired or missing source remains unavailable. When one scheduled observation refresh misses its deadline, other cohorts may keep serving the last snapshot for up to 45 more seconds, with its age in meta.cache_age_s and its completion time in snapshot_as_of; a second missed refresh in a row returns 503 read_model_warming. An expired in-play source returns 503 read_model_warming even within generation grace. Funnel diagnostics describe the warmed generation/category accounting rather than the selected league/type/ID input census. admission=most_held_48h with cohort=wider_holder opts in to the most-held selection instead of the default one: per sport, up to 8 markets kicking off within 48 hours, most graded holders first, then volume, then soonest kickoff, at most 4 per event, recomputed every refresh; every row carries admitted_by most_held_48h, the response echoes admission, and funnel, coverage and degradation describe that selection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.GetEdgeHunter(new GetEdgeHunterRequest());
    // TODO: Handle 'response' of type ApiV1EdgeHunterResponse
}
catch (ApiException<GetEdgeHunterError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEdgeHunterRequest](src/XinsiderCom0/Requests/Markets/GetEdgeHunterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1EdgeHunterResponse](src/XinsiderCom0/Models/AnyOf/ApiV1EdgeHunterResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetEdgeHunterError](src/XinsiderCom0/Errors/GetEdgeHunterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketCandlesResponse&gt; GetMarketCandles(GetMarketCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provider-first bucketed OHLC price candles for a market's outcome tokens, derived from our stored copy of the Polymarket CLOB prices-history series (the same series the market-detail chart renders; covers open and resolved markets). Because the stored data is daily, a 1d bucket typically carries one point so its open/high/low/close all equal that day's close; 1w aggregates real OHLC across the observed daily closes. No intraday fidelity is fabricated. Query field names and recognized values are URL-decoded; duplicate recognized fields use the last value and unknown fields are ignored. When both bounds are present, from must be less than or equal to to; malformed or inverted bounds answer 400.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.GetMarketCandles(new GetMarketCandlesRequest
    {
        ConditionId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1MarketCandlesResponse
}
catch (ApiException<GetMarketCandlesError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMarketCandlesRequest](src/XinsiderCom0/Requests/Markets/GetMarketCandlesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketCandlesResponse](src/XinsiderCom0/Models/ApiV1MarketCandlesResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetMarketCandlesError](src/XinsiderCom0/Errors/GetMarketCandlesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; GetMarketContextMarkdown(GetMarketContextMarkdownRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Authenticated, self-contained Polymarket market evidence document. Renders the same typed data as the market snapshot with trust included: identity, outcome labels and tokens, cached quotes, liquidity, live sports, and per-source freshness or unavailable reasons. Provider text is encoded as indented JSON data. Accepts raw or mkt_-prefixed condition IDs. Unknown markets return 404. No ETag or conditional requests; use the snapshot JSON route for those.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.GetMarketContextMarkdown(new GetMarketContextMarkdownRequest
    {
        ConditionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<GetMarketContextMarkdownError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMarketContextMarkdownRequest](src/XinsiderCom0/Requests/Markets/GetMarketContextMarkdownRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetMarketContextMarkdownError](src/XinsiderCom0/Errors/GetMarketContextMarkdownError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketFlowResponse&gt; GetMarketFlow(GetMarketFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Canonical since #16312; GET /api/v1/market/{condition_id}/intel is its deprecated alias and serves the same body under object market_intel. One market's flow and top positions: the signed flow of every tracked large trade in the window (net_flow_usd and its YES or NO direction), the large-trade count, gross buy and sell volumes, and the top five graded trader positions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.GetMarketFlow(new GetMarketFlowRequest { ConditionId = "some example string" });
    // TODO: Handle 'response' of type ApiV1MarketFlowResponse
}
catch (ApiException<GetMarketFlowError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMarketFlowRequest](src/XinsiderCom0/Requests/Markets/GetMarketFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketFlowResponse](src/XinsiderCom0/Models/ApiV1MarketFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetMarketFlowError](src/XinsiderCom0/Errors/GetMarketFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketHoldersResponse&gt; GetMarketHolders(GetMarketHoldersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The graded holder roster of one market, the list a Pick of the Day shows for its market, for any Polymarket market: every S/A/B wallet with open shares on either outcome, from a complete provider holder scan, each with its shares, Polymarket's own currentValue for the leg, its grade, its win record in the market's category, and its badges. Both outcomes are listed; a wallet holding both is listed once on its net side. Ordered by current_value_usd DESC, then shares DESC, then address. The roster is computed at most once a minute per market and shared by every caller; a page is cut from that roster, so paging is cheap and `total` is exact. An answer whose scan saw no wallet at all (`scan.wallet_count` 0), on an open market before its end date, is kept for up to an hour while no trade in that market is seen after the scan; `meta.cache_age_s` gives its age. The route never widens past the graded cohort: `scan.wallet_count` reports every wallet the walk saw, graded or not. An incomplete, unstable or failed scan is a 503 with Retry-After, never a shorter list. Cold reads are shared per account (#28752): a request for a market with no cached roster and no cached complete scan walks Polymarket, and an account may start 6 such walks a minute, in bursts of up to 400. Over that share the answer is 429 rate_limited with error.reason cold_read_limited and Retry-After, and nothing is walked; a market whose roster or scan is cached, including one another caller just read, still answers and spends no share. A complete scan in which no S, A or B wallet holds either outcome is a 200 with an empty holders list and zero totals; retrying cannot change it. The cohort is S, A and B by the wallet's current grade (`traders.latest_grade`); a C, D, F or ungraded wallet is never listed here and appears only inside `scan.wallet_count`. A count here will not match GET /api/v1/positions for the same market, and the cohort is only one of three reasons: /positions reads the `wallet_positions` mirror rather than this live provider scan, and without a `wallet` its `min_size` defaults to 100 USD, so it drops the smaller legs this route keeps. Read a difference as all three, never as a grade count. This is current state and takes no as-of parameter: the roster is at most 60 s old over a provider walk at most 180 s old (an answer with no wallet at all, at most an hour), and `scan.fetched_at` is the only timestamp on it. For a point-in-time roster, snapshot this route yourself on your own schedule; the one frozen roster the API serves is `display_holders` on GET /api/v1/pick-of-the-day, for that pick's market and backed side at publication.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.GetMarketHolders(new GetMarketHoldersRequest
    {
        ConditionId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1MarketHoldersResponse
}
catch (ApiException<GetMarketHoldersError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMarketHoldersRequest](src/XinsiderCom0/Requests/Markets/GetMarketHoldersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketHoldersResponse](src/XinsiderCom0/Models/ApiV1MarketHoldersResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetMarketHoldersError](src/XinsiderCom0/Errors/GetMarketHoldersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketIntelResponse&gt; GetMarketIntel(GetMarketIntelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated since #16312: use GET /api/v1/market/{condition_id}/flow, which serves the same body under object market_flow. This path stays live until its sunset on 2027-02-01 (#29351), keeps object market_intel, and answers with Deprecation, Sunset and successor Link headers; from that date it answers 410 Gone with error.code endpoint_retired. One market's flow and top positions: the signed flow of every tracked large trade in the window (net_flow_usd and its YES or NO direction), the large-trade count, gross buy and sell volumes, and the top five graded trader positions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.GetMarketIntel(new GetMarketIntelRequest
    {
        ConditionId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1MarketIntelResponse
}
catch (ApiException<GetMarketIntelError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMarketIntelRequest](src/XinsiderCom0/Requests/Markets/GetMarketIntelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketIntelResponse](src/XinsiderCom0/Models/ApiV1MarketIntelResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetMarketIntelError](src/XinsiderCom0/Errors/GetMarketIntelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketSnapshotResponse&gt; GetMarketSnapshot(GetMarketSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provider-first market card snapshot with canonical identity, outcome labels, cached top-of-book when available, liquidity, live sports context, and explicit freshness/unavailable states.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.GetMarketSnapshot(new GetMarketSnapshotRequest
    {
        ConditionId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1MarketSnapshotResponse
}
catch (ApiException<GetMarketSnapshotError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMarketSnapshotRequest](src/XinsiderCom0/Requests/Markets/GetMarketSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketSnapshotResponse](src/XinsiderCom0/Models/ApiV1MarketSnapshotResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetMarketSnapshotError](src/XinsiderCom0/Errors/GetMarketSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPreGameSideObservations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retired permanently. Authenticated requests return 410 endpoint_retired and no sports data. Use GET /api/v1/edge-hunter?view=observations with Max to retain the full records and advanced query capabilities. Restart pagination at page one; retired route cursors cannot be reused.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Markets.ListPreGameSideObservations();
}
catch (ApiException<ListPreGameSideObservationsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListPreGameSideObservationsError](src/XinsiderCom0/Errors/ListPreGameSideObservationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPreGameSides(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retired permanently. Authenticated requests return 410 endpoint_retired and no sports data. Use GET /api/v1/edge-hunter?view=signals with Max to retain the full records and advanced query capabilities. Restart pagination at page one; retired route cursors cannot be reused.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Markets.ListPreGameSides();
}
catch (ApiException<ListPreGameSidesError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListPreGameSidesError](src/XinsiderCom0/Errors/ListPreGameSidesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketsSharpMoneyFlowsResponse&gt; ListSharpMoneyFlows(ListSharpMoneyFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Canonical path for ranked sharp-money flows; /api/v1/markets/smart-money-flows remains live as a deprecated byte-identical alias of it. Ranks sports and esports markets (#27306) by absolute net S/A/B-grade whale flow over a requested timeframe. Use this discovery endpoint to answer where sharp money is flowing before drilling into a specific market with /api/v1/market/{condition_id}/flow. Pagination is anchored by an opaque cursor carrying the first-page as_of timestamp, normalized effective filters, ranking revision and aggregate collection revision; a changed filter or collection returns `cursor_expired` so callers request the first page again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.ListSharpMoneyFlows(new ListSharpMoneyFlowsRequest());
    // TODO: Handle 'response' of type ApiV1MarketsSharpMoneyFlowsResponse
}
catch (ApiException<ListSharpMoneyFlowsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSharpMoneyFlowsRequest](src/XinsiderCom0/Requests/Markets/ListSharpMoneyFlowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketsSharpMoneyFlowsResponse](src/XinsiderCom0/Models/ApiV1MarketsSharpMoneyFlowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListSharpMoneyFlowsError](src/XinsiderCom0/Errors/ListSharpMoneyFlowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketsSmartMoneyFlowsResponse&gt; ListSmartMoneyFlows(ListSmartMoneyFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ranks sports and esports markets (#27306) by absolute net S/A/B-grade whale flow over a requested timeframe. Use this discovery endpoint to answer where sharp money is flowing before drilling into a specific market with /api/v1/market/{condition_id}/flow. Pagination is anchored by an opaque cursor carrying the first-page as_of timestamp, normalized effective filters, ranking revision and aggregate collection revision; a changed filter or collection returns `cursor_expired` so callers request the first page again. Deprecated alias of GET /api/v1/markets/sharp-money-flows, kept live until its sunset on 2027-02-01 (#29351); every response carries `Deprecation: @1783276950` (RFC 9745, 2026-07-05T18:42:30Z) and a `Link` to the successor (`rel="successor-version"`) and to the versioning policy (`rel="deprecation"`). `Sunset: Mon, 01 Feb 2027 00:00:00 GMT` (RFC 8594) names that date, after which the path answers 410 Gone with error.code endpoint_retired.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.ListSmartMoneyFlows(new ListSmartMoneyFlowsRequest());
    // TODO: Handle 'response' of type ApiV1MarketsSmartMoneyFlowsResponse
}
catch (ApiException<ListSmartMoneyFlowsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSmartMoneyFlowsRequest](src/XinsiderCom0/Requests/Markets/ListSmartMoneyFlowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketsSmartMoneyFlowsResponse](src/XinsiderCom0/Models/ApiV1MarketsSmartMoneyFlowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListSmartMoneyFlowsError](src/XinsiderCom0/Errors/ListSmartMoneyFlowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSportsEdgeObservations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retired permanently. Authenticated requests return 410 endpoint_retired and no sports data. Use GET /api/v1/edge-hunter?view=observations with Max to retain the full records and advanced query capabilities. Restart pagination at page one; retired route cursors cannot be reused.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Markets.ListSportsEdgeObservations();
}
catch (ApiException<ListSportsEdgeObservationsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListSportsEdgeObservationsError](src/XinsiderCom0/Errors/ListSportsEdgeObservationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSportsEdgeSignals(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retired permanently. Authenticated requests return 410 endpoint_retired and no sports data. Use GET /api/v1/edge-hunter?view=signals with Max to retain the full records and advanced query capabilities. Restart pagination at page one; retired route cursors cannot be reused.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Markets.ListSportsEdgeSignals();
}
catch (ApiException<ListSportsEdgeSignalsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListSportsEdgeSignalsError](src/XinsiderCom0/Errors/ListSportsEdgeSignalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1MarketsSearchResponse&gt; SearchMarkets(SearchMarketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search prediction markets by keyword. Returns representative market matches with status, category, and platform metadata. Cursor pagination advances over grouped market results rather than raw sub-market rows. Returns sports and esports markets only (#27411).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Markets.SearchMarkets(new SearchMarketsRequest { Q = "some example string" });
    // TODO: Handle 'response' of type ApiV1MarketsSearchResponse
}
catch (ApiException<SearchMarketsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchMarketsRequest](src/XinsiderCom0/Requests/Markets/SearchMarketsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1MarketsSearchResponse](src/XinsiderCom0/Models/ApiV1MarketsSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[SearchMarketsError](src/XinsiderCom0/Errors/SearchMarketsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Onboarding

> Source: [Onboarding](src/XinsiderCom0/Api/Onboarding.cs)

<details>
<summary><code>Task&lt;ApiV1AgentsRegisterResponse&gt; RegisterAgent(RegisterAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Self-serve agent onboarding: no account, no request body, no human step. Returns a sandbox API key (oxi_sk_test_...) and the path to live access. The key works only on the sandbox server (https://0xinsider.com/sandbox/api/v1), where it is optional: send it as Authorization: Bearer to exercise the credential path, and the sandbox answers a malformed key with the production 401. Nothing is stored, so the key cannot be listed or revoked and does not expire; register again for a new one. The live API answers a sandbox key with 401 invalid_api_key and error.reason sandbox_api_key. Live data needs an account with an active Pro subscription, and either an oxi_sk_live_ key from https://0xinsider.com/developers or an OAuth access token (https://0xinsider.com/auth.md). The request body is not read.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onboarding.RegisterAgent(new RegisterAgentRequest());
    // TODO: Handle 'response' of type ApiV1AgentsRegisterResponse
}
catch (ApiException<RegisterAgentError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterAgentRequest](src/XinsiderCom0/Requests/Onboarding/RegisterAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1AgentsRegisterResponse](src/XinsiderCom0/Models/ApiV1AgentsRegisterResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[RegisterAgentError](src/XinsiderCom0/Errors/RegisterAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PickOfTheDayApi

> Source: [PickOfTheDayApi](src/XinsiderCom0/Api/PickOfTheDayApi.cs)

<details>
<summary><code>Task&lt;ApiV1PickOfTheDayResponse&gt; GetPickOfTheDay(GetPickOfTheDayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns entitled published picks for the current product day. Pro includes five selections in total: the designated free selection and the first four non-free selections in publication order. Max opens every available selection, up to twenty-five. A day can include multiple selections from the same game. Same-game picks share exposure and need not be independent; retain each `pick_id` instead of deduplicating by game. Both read resolved picks. Publication prices and backing are frozen; a prior day never appears here, so use the archive.

Stable `pick_id` values identify selections. `publication_order` describes presentation and `is_free_selection` describes access; neither is a quality rating. Standing selections retain their identity, slot, and release schedule. Later additions fill available slots. Historical IDs, order, and proof bytes remain unchanged.

Unauthorized unresolved selections appear only as identity-free `locked_picks` containing `pick_rank` and `required_tier`. When only locked selections are published, HTTP 200 carries `state=none`, `picks=[]`, `pick_count=0`, and an Upgrade to Max message. Proof warming applies only to entitled picks.

`scheduled_picks` contains only entitled slots and retains required `release_at` and `kickoff`. Unauthorized scheduled selections expose no game identity or release time.

When no active pick is available, including after cancelled recommendations are withdrawn, HTTP 404 carries `error.code="not_found"` and `error.reason="pick_not_released"`. Branch on the reason and schedule one request using `Retry-After` or `error.retry_at` instead of polling. This advisory retry does not reveal an unauthorized game's release time.

Final sporting scores are retained for resolved picks after the event is confirmed ended and both sides have verified scores. A result without a verified final stays unavailable; a win/loss outcome alone does not establish a sporting score. Existing sports_context fields and return calculations are unchanged.

Withdrawn picks are excluded from current and dated recommendations, the archive, and its statistics, even after market settlement. The public ledger retains every published commitment under its original identity and proof bytes. Provider settlement still determines the recorded result. Request and response fields are unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickOfTheDayApi.GetPickOfTheDay(new GetPickOfTheDayRequest());
    // TODO: Handle 'response' of type ApiV1PickOfTheDayResponse
}
catch (ApiException<GetPickOfTheDayError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPickOfTheDayRequest](src/XinsiderCom0/Requests/PickOfTheDayApi/GetPickOfTheDayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1PickOfTheDayResponse](src/XinsiderCom0/Models/ApiV1PickOfTheDayResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetPickOfTheDayError](src/XinsiderCom0/Errors/GetPickOfTheDayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1PickOfTheDayArchiveResponse&gt; GetPickOfTheDayArchive(GetPickOfTheDayArchiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns published picks that have not been withdrawn, with their outcome, modeled return, unit score, closing-line value, and cumulative record. Resolved game details and results are public. For unauthorized unresolved selections, game identity, category, image, publication time, and backed facts are omitted; `required_tier` and `backed_side_locked` provide an upgrade action. Pro includes the designated free selection and the first four non-free selections in publication order, five in total. Max opens every available selection, up to twenty-five.

Stable `pick_id` values identify selections. Historical picks retain their original IDs, order, and proof bytes. `publication_order` describes presentation and `is_free_selection` records access designation; neither is a quality rating. New selections use a neutral presentation order, while standing selections retain their identity, slot, and release schedule.

Each row carries measured CLV or the reason it was not measured. Coverage is the share of resolved picks published before kickoff that have measured CLV. A post-kickoff publication is `not_applicable`.

Withdrawn recommendations are excluded from archive rows, daily counts, and all track-record statistics, including CLV, financial aggregates, and the cumulative series. Later market settlement does not restore them to the archive. The public ledger retains every published commitment under its original pick_id and proof bytes. Request and response fields are unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickOfTheDayApi.GetPickOfTheDayArchive(new GetPickOfTheDayArchiveRequest());
    // TODO: Handle 'response' of type ApiV1PickOfTheDayArchiveResponse
}
catch (ApiException<GetPickOfTheDayArchiveError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPickOfTheDayArchiveRequest](src/XinsiderCom0/Requests/PickOfTheDayApi/GetPickOfTheDayArchiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1PickOfTheDayArchiveResponse](src/XinsiderCom0/Models/ApiV1PickOfTheDayArchiveResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetPickOfTheDayArchiveError](src/XinsiderCom0/Errors/GetPickOfTheDayArchiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1PickOfTheDayLedgerResponse&gt; GetPickOfTheDayLedger(GetPickOfTheDayLedgerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the pre-game commitment for every published pick, so the public track record can be checked by someone who was not watching when the pick dropped.

One entry per (pick_date, pick_rank), ascending by pick_date then pick_rank, in one of three states. `sealed` is an unresolved pick: the hash, the algorithm, the seal instant, and nothing that states a side or a price. `opened` is a settled pick: the nonce and the exact canonical payload the hash was taken over. `uncommitted` is a pick with no commitment -- published before the scheme existed, or one that reached kickoff unsealed -- named rather than omitted.

To verify an opened entry: serialize nothing. Take the bytes of the `payload` object exactly as received, append the `commitment_nonce` decoded from hex, and sha256 the result; it equals `commitment_hash`. The payload is canonical JSON -- keys sorted by UTF-8 byte value, no insignificant whitespace, decimals as strings at full stored precision, timestamps whole-second UTC with a literal Z -- and it is served byte for byte as it was hashed.

This is a proof contract, not the archive's display contract: nothing here is formatted for rendering, so an entry changes only when the pick does. Unresolved ledger entries omit game identity and kickoff; sealed_at remains public commitment provenance. A commitment is never written after kickoff and never rewritten by an outcome correction; `resolved_at` moving under an unchanged `commitment_hash` is a corrected market re-mapping an already-settled pick.

Withdrawal from current recommendations or the product archive does not remove a published ledger entry. The ledger retains every published commitment under its original identity and proof bytes; canonical market settlement still determines the recorded result.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickOfTheDayApi.GetPickOfTheDayLedger(new GetPickOfTheDayLedgerRequest());
    // TODO: Handle 'response' of type ApiV1PickOfTheDayLedgerResponse
}
catch (ApiException<GetPickOfTheDayLedgerError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPickOfTheDayLedgerRequest](src/XinsiderCom0/Requests/PickOfTheDayApi/GetPickOfTheDayLedgerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1PickOfTheDayLedgerResponse](src/XinsiderCom0/Models/ApiV1PickOfTheDayLedgerResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetPickOfTheDayLedgerError](src/XinsiderCom0/Errors/GetPickOfTheDayLedgerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry&gt; GetPickOfTheDayLedgerEntry(GetPickOfTheDayLedgerEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Public read of one published pick by its stable decimal-string pick_id. Same proof gating, canonical bytes, ETag and integrity failures as the ledger. Invalid ids return 400; absent or unpublished picks return 404. Withdrawal from recommendations or the archive does not remove a published ledger entry.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PickOfTheDayApi.GetPickOfTheDayLedgerEntry(new GetPickOfTheDayLedgerEntryRequest
    {
        PickId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry
}
catch (ApiException<GetPickOfTheDayLedgerEntryError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPickOfTheDayLedgerEntryRequest](src/XinsiderCom0/Requests/PickOfTheDayApi/GetPickOfTheDayLedgerEntryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry](src/XinsiderCom0/Models/ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetPickOfTheDayLedgerEntryError](src/XinsiderCom0/Errors/GetPickOfTheDayLedgerEntryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Positions

> Source: [Positions](src/XinsiderCom0/Api/Positions.cs)

<details>
<summary><code>Task&lt;ApiV1PositionsResponse&gt; ListPositions(ListPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current positions-board feed backed by the wallet_positions mirror. Ordered by current_value_usd DESC with deterministic (wallet, condition_id, outcome_index) tiebreakers. Pre-reconcile rows (current_value_usd IS NULL) are excluded. Positions on resolved markets are excluded: a position leaves the feed when its market resolves, so a condition_id read of a resolved market returns no rows. Positions on markets outside sports and esports are excluded on every read, the board and wallet reads included. Cursor-paginated. Every filter pushes into SQL. Deep cursor pages cost the same as the first page: the value bounds and the cursor are index conditions, so a page never rescans the feed from the top. With wallet, the same feed is read for one wallet or a book of up to 25 wallets from each wallet's own ordered index range, so the pages are that wallet's complete reconciled binary open positions on sports and esports markets and the cost is the page, never the board. min_size defaults to 100 on the board read, so a request with no wallet and no min_size drops positions valued under 100 USD; with wallet it defaults to 0 instead. Send min_size=0 to include every reconciled position. What a wallet read does not return: positions with shares at 0 (closed), positions on resolved markets (redeemable or already redeemed), positions on markets outside sports and esports, rows the reconciler has not valued yet (current_value_usd IS NULL), and non-binary outcomes; per-row last_reconciled_at and freshness say how old each valuation is. Each row also carries additive `exact` source atoms as decimal strings with unit, scale and basis metadata; parse those values with decimal-safe arithmetic and do not reconstruct them from the display-safe numeric fields. The response adds a top-level `data_quality` object beside `data`, with positions, trader, and market groups owned by `wallet_positions.last_reconciled_at|updated_at`, `traders.last_synced`, and `market_canonical.last_refreshed_at`. Its stored clocks are part of the ETag; `meta` continues to hold transport cache facts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Positions.ListPositions(new ListPositionsRequest());
    // TODO: Handle 'response' of type ApiV1PositionsResponse
}
catch (ApiException<ListPositionsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPositionsRequest](src/XinsiderCom0/Requests/Positions/ListPositionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1PositionsResponse](src/XinsiderCom0/Models/ApiV1PositionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListPositionsError](src/XinsiderCom0/Errors/ListPositionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Reports

> Source: [Reports](src/XinsiderCom0/Api/Reports.cs)

<details>
<summary><code>Task&lt;ApiV1ReportsDailyResponse&gt; GetDailyReportSnapshot(GetDailyReportSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a dated daily whale-activity report snapshot with source_range, snapshot.status, completeness, and reconciliation metadata. Report whale volume is local whale-alert activity volume, not provider lifetime trader volume.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reports.GetDailyReportSnapshot(new GetDailyReportSnapshotRequest
    {
        Date = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1ReportsDailyResponse
}
catch (ApiException<GetDailyReportSnapshotError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDailyReportSnapshotRequest](src/XinsiderCom0/Requests/Reports/GetDailyReportSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ReportsDailyResponse](src/XinsiderCom0/Models/ApiV1ReportsDailyResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetDailyReportSnapshotError](src/XinsiderCom0/Errors/GetDailyReportSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1ReportsMonthlyResponse&gt; GetMonthlyReportSnapshot(GetMonthlyReportSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a UTC monthly whale-activity report snapshot with source_range, completeness, and reconciliation metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reports.GetMonthlyReportSnapshot(new GetMonthlyReportSnapshotRequest
    {
        Month = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1ReportsMonthlyResponse
}
catch (ApiException<GetMonthlyReportSnapshotError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMonthlyReportSnapshotRequest](src/XinsiderCom0/Requests/Reports/GetMonthlyReportSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ReportsMonthlyResponse](src/XinsiderCom0/Models/ApiV1ReportsMonthlyResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetMonthlyReportSnapshotError](src/XinsiderCom0/Errors/GetMonthlyReportSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1ReportsResponse&gt; GetReports(GetReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unified convenience route (#4975) that consolidates the three singular report routes. Dispatches to the exact per-granularity cap (daily 50, weekly 100, monthly 200) and date window the legacy /api/v1/reports/{daily,weekly,monthly} routes use, so the response body is byte-identical to the matching legacy route for the same period. An ISO weekly period is a durable canonical snapshot; an explicit weekly from,to pair is an exact ephemeral range limited to 31 inclusive UTC days and never creates a persisted snapshot identity. A wider explicit range returns 400 invalid_query. The three legacy routes stay live. Also reachable via the MCP get_report selector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reports.GetReports(new GetReportsRequest
    {
        Granularity = Granularity.Daily,
        Period = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1ReportsResponse
}
catch (ApiException<GetReportsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReportsRequest](src/XinsiderCom0/Requests/Reports/GetReportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ReportsResponse](src/XinsiderCom0/Models/ApiV1ReportsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetReportsError](src/XinsiderCom0/Errors/GetReportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1ReportsWeeklyResponse&gt; GetWeeklyReportSnapshot(GetWeeklyReportSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a weekly whale-activity report snapshot. Pass an ISO YYYY-WW token for a durable canonical snapshot, or an exact from/to UTC range of at most 31 inclusive days for an ephemeral response. The response identifies closed ranges as final and current ranges as rolling.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reports.GetWeeklyReportSnapshot(new GetWeeklyReportSnapshotRequest());
    // TODO: Handle 'response' of type ApiV1ReportsWeeklyResponse
}
catch (ApiException<GetWeeklyReportSnapshotError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWeeklyReportSnapshotRequest](src/XinsiderCom0/Requests/Reports/GetWeeklyReportSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1ReportsWeeklyResponse](src/XinsiderCom0/Models/ApiV1ReportsWeeklyResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetWeeklyReportSnapshotError](src/XinsiderCom0/Errors/GetWeeklyReportSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Streaming

> Source: [Streaming](src/XinsiderCom0/Api/Streaming.cs)

<details>
<summary><code>Task&lt;IAsyncEnumerable&lt;string&gt;&gt; GetStream(GetStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Server-Sent Events stream of the live feed envelopes the platform already broadcasts (whale-trade pulses and other public/Pro feed events). Forwards the same backend-owned envelope shape as the internal feed; no provider data is recomputed. LiveScoreChanged frames may include optional live_score.tennis_points from API-Tennis in scoreboard order. This group has independent source_revision, observed_at, expires_at, set_number, and games; serving_side is omitted when unknown. Discard the group at expiry or set/game mismatch, and never compare its revision with the enclosing Polymarket score revision. Use event=LiveScoreChanged without market, wallet, grade, or size filters to receive these frames, which carry event_slug rather than condition_id. Authenticated via the oxi_sk Bearer key like every other /api/v1 endpoint, and limited to a small number of concurrent connections per API key and a cluster-wide ceiling across all keys (HTTP 429 with Retry-After when either cap is exceeded; HTTP 503 with Retry-After if a required Redis service is briefly unavailable). Each delivered frame carries an SSE id from one cluster-shared sequence that remains valid across backend replicas and process restarts. Reconnect with the Last-Event-ID header (or the last_event_id / seq query fallback) to replay the missed window before resuming live. When the requested resume point is older than the retained window, ahead of the current sequence, separated from live delivery by an uncovered gap, or the server's sequence counter restarts mid-stream (a completeness.status of truncated, lagged, or reset), the stream emits a resync marker event (event: resync) instead of silently skipping frames. Idle connections receive periodic ': keep-alive' comment lines. This is a long-lived response: keep the connection open and read frames as they arrive. Authorization is re-checked for as long as the stream is open: checks become due every 30 seconds and the credential cache has a 10-second TTL. Body polling and lookup I/O can delay terminal delivery. A key that is revoked, expired or rotated, or an account that is deleted, locked or no longer subscribed, ends the stream with one terminal 'event: error' frame and then closes the connection. The frame's JSON is { type: 'error', error: , retry: }; retry is false for every credential and account refusal (a reconnect is refused with the same 401, 402, 403 or 423), and true only when the credential store stopped answering (code rate_limit_unavailable with reason database_unavailable when protected-delivery grace expires 90 seconds after the last confirmed check; terminal arrival depends on body polling), in which case reconnect after the error's retry_at with Last-Event-ID set to the frame's id to resume. Replay uses the same ongoing authorization as live delivery. When a paused response resumes, due authorization and terminal controls run before another protected replay frame is emitted; bytes already handed to HTTP cannot be recalled. A healthy response paused beyond the grace period must complete one fresh check before protected delivery resumes. Compatible unexpired tennis_points survives temporary supplemental snapshot unavailability or contention; expiry and set/game mismatch still clear it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streaming.GetStream(new GetStreamRequest());
    // TODO: Handle 'response' of type IAsyncEnumerable<string>
}
catch (ApiException<GetStreamError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamRequest](src/XinsiderCom0/Requests/Streaming/GetStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IAsyncEnumerable&lt;string&gt;</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetStreamError](src/XinsiderCom0/Errors/GetStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SuspiciousTrades

> Source: [SuspiciousTrades](src/XinsiderCom0/Api/SuspiciousTrades.cs)

<details>
<summary><code>Task&lt;ApiV1SuspiciousTradesResponseGetSuspiciousTrade&gt; GetSuspiciousTrade(GetSuspiciousTradeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one suspicious trade by raw whale_alerts.id or the rf_-prefixed id emitted by list responses. A flag on a market outside sports and esports returns 404 not_found with error.reason=market_out_of_scope (#27305); stop requesting it. Canonical since 2026-09-23; GET /api/v1/insider-radar/{id} is its deprecated alias and keeps answering object: radar_flag.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SuspiciousTrades.GetSuspiciousTrade(new GetSuspiciousTradeRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1SuspiciousTradesResponseGetSuspiciousTrade
}
catch (ApiException<GetSuspiciousTradeError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSuspiciousTradeRequest](src/XinsiderCom0/Requests/SuspiciousTrades/GetSuspiciousTradeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1SuspiciousTradesResponseGetSuspiciousTrade](src/XinsiderCom0/Models/ApiV1SuspiciousTradesResponseGetSuspiciousTrade.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetSuspiciousTradeError](src/XinsiderCom0/Errors/GetSuspiciousTradeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1SuspiciousTradesResponse&gt; ListSuspiciousTrades(ListSuspiciousTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stored trades whose recorded suspicion score meets the live flag threshold. Evidence contains the scorer's stored signals. Cursor-paginated by suspicion score. mode=live (default) uses fresh cached pages; mode=stable pins pagination to one published scoring generation and returns cursor_expired when scores or filters change. Sports and esports markets only (#27305): a flag on a market outside product scope is not listed, and the detail route answers it 404 not_found with error.reason=market_out_of_scope. Canonical since 2026-09-23; GET /api/v1/insider-radar is its deprecated alias.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SuspiciousTrades.ListSuspiciousTrades(new ListSuspiciousTradesRequest());
    // TODO: Handle 'response' of type ApiV1SuspiciousTradesResponse
}
catch (ApiException<ListSuspiciousTradesError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSuspiciousTradesRequest](src/XinsiderCom0/Requests/SuspiciousTrades/ListSuspiciousTradesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1SuspiciousTradesResponse](src/XinsiderCom0/Models/ApiV1SuspiciousTradesResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListSuspiciousTradesError](src/XinsiderCom0/Errors/ListSuspiciousTradesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SystemApi

> Source: [SystemApi](src/XinsiderCom0/Api/SystemApi.cs)

<details>
<summary><code>Task&lt;ApiV1Response&gt; GetApiDiscovery(GetApiDiscoveryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unauthenticated API-origin discovery document pointing agents to the canonical API base URL, full docs, web-origin OpenAPI spec, health check, and the COMPLETE index of authenticated data routes. data.authenticated_routes is the whole authenticated route surface, not a sample: it carries every authenticated route this spec documents, so an agent that starts here never has to guess a path. The index is a hand-maintained const in backend/src/api_v1/discovery.rs kept in step with this spec by review; no automated check compares the two, so treat this spec as authoritative if they ever disagree.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.GetApiDiscovery(new GetApiDiscoveryRequest());
    // TODO: Handle 'response' of type ApiV1Response
}
catch (ApiException<GetApiDiscoveryError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiDiscoveryRequest](src/XinsiderCom0/Requests/SystemApi/GetApiDiscoveryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1Response](src/XinsiderCom0/Models/ApiV1Response.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetApiDiscoveryError](src/XinsiderCom0/Errors/GetApiDiscoveryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1CoverageResponse&gt; GetCoverage(GetCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unauthenticated discovery endpoint that declares which V1 data surfaces the API serves for Polymarket, the one venue it covers. Every capability reports supported. Coverage is sports and esports markets only (#27299): a market outside them answers 404 not_found with error.reason market_out_of_scope, and a category filter outside them answers 400 bad_request with param category on the reads that filter by it: large trades and their history, large positions, the leaderboard, market search and explore, and sharp-money flows. GET /api/v1/positions and GET /api/v1/trader/{address}/categories do not refuse a category value (#27581). Canonical since #16315; GET /api/v1/platforms is its deprecated alias with the same body.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.GetCoverage(new GetCoverageRequest());
    // TODO: Handle 'response' of type ApiV1CoverageResponse
}
catch (ApiException<GetCoverageError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCoverageRequest](src/XinsiderCom0/Requests/SystemApi/GetCoverageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1CoverageResponse](src/XinsiderCom0/Models/ApiV1CoverageResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetCoverageError](src/XinsiderCom0/Errors/GetCoverageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1HealthResponse&gt; GetHealth(GetHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns API health status. No authentication required. Limited to 120 requests per minute per IP.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.GetHealth(new GetHealthRequest());
    // TODO: Handle 'response' of type ApiV1HealthResponse
}
catch (ApiException<GetHealthError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHealthRequest](src/XinsiderCom0/Requests/SystemApi/GetHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1HealthResponse](src/XinsiderCom0/Models/ApiV1HealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetHealthError](src/XinsiderCom0/Errors/GetHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1PlatformsResponse&gt; GetPlatforms(GetPlatformsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated since #16315: use GET /api/v1/coverage, which serves the same body. This path stays live until its sunset on 2027-02-01 (#29351) and answers with Deprecation, Sunset and successor Link headers; from that date it answers 410 Gone with error.code endpoint_retired. Unauthenticated discovery endpoint that declares which V1 data surfaces the API serves for Polymarket, the one venue it covers. Every capability reports supported. Coverage is sports and esports markets only (#27299): a market outside them answers 404 not_found with error.reason market_out_of_scope, and a category filter outside them answers 400 bad_request with param category on the reads that filter by it: large trades and their history, large positions, the leaderboard, market search and explore, and sharp-money flows. GET /api/v1/positions and GET /api/v1/trader/{address}/categories do not refuse a category value (#27581).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.GetPlatforms(new GetPlatformsRequest());
    // TODO: Handle 'response' of type ApiV1PlatformsResponse
}
catch (ApiException<GetPlatformsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPlatformsRequest](src/XinsiderCom0/Requests/SystemApi/GetPlatformsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1PlatformsResponse](src/XinsiderCom0/Models/ApiV1PlatformsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetPlatformsError](src/XinsiderCom0/Errors/GetPlatformsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RedirectApiOpenapiSpec(RedirectApiOpenapiSpecRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unauthenticated API-origin compatibility redirect to the canonical web-origin OpenAPI JSON document at https://0xinsider.com/api/v1/openapi.json.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SystemApi.RedirectApiOpenapiSpec(new RedirectApiOpenapiSpecRequest());
}
catch (ApiException<RedirectApiOpenapiSpecError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RedirectApiOpenapiSpecRequest](src/XinsiderCom0/Requests/SystemApi/RedirectApiOpenapiSpecRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[RedirectApiOpenapiSpecError](src/XinsiderCom0/Errors/RedirectApiOpenapiSpecError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Traders

> Source: [Traders](src/XinsiderCom0/Api/Traders.cs)

<details>
<summary><code>Task&lt;ApiV1TradersBatchResponse&gt; BatchGetTraders(BatchGetTradersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns traders for 1-25 wallet addresses or known usernames. Results preserve request order, duplicate inputs return duplicate rows, and each item is charged one batch item unit before execution. A wallet address this API does not track yet returns data with sync_status "unknown", matching the single trader endpoint. A username, trd_ id or numeric trader id that resolves to no trader is a per-item not_found error with error.param "traders", never an ok row keyed on the input.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.BatchGetTraders(new BatchGetTradersRequest
    {
        Body = new ApiV1TradersBatchRequest
        {
            Traders = ["swisstony", "0x0000000000000000000000000000000000000000"],
            Expand = [ExpandVariantKiupkc.Strategy],
        },
    });
    // TODO: Handle 'response' of type ApiV1TradersBatchResponse
}
catch (ApiException<BatchGetTradersError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetTradersRequest](src/XinsiderCom0/Requests/Traders/BatchGetTradersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TradersBatchResponse](src/XinsiderCom0/Models/ApiV1TradersBatchResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[BatchGetTradersError](src/XinsiderCom0/Errors/BatchGetTradersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TraderExportJob&gt; CancelTraderExport(CancelTraderExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a submitted export and returns the job resource, the same shape the status route returns. A queued job reads cancelled at once and no worker will start it. A running job reads cancel_requested until the worker reaches its next safe point, then cancelled: the worker checks every 5 seconds while it reads the snapshot and between upload parts, and once more at the last point before the file is published; a storage request already in flight finishes first (each is bounded at 120 seconds), and a partial upload is discarded. If the worker itself stops first, the job reads cancelled as that worker shuts down for a deploy, and otherwise within a minute of its 30-minute lease lapsing. A job a cancel can no longer reach is returned unchanged with 200: once its upload is being completed it finishes as ready (or reconcile_required, then ready or failed), and ready, failed, expired and cancelled jobs are terminal. A cancel never deletes a ready file; compare status before and after. Repeating the request is safe: it converges on the same state and never repeats a transition, so a client that lost the answer can send it again or read the status route. While terminal is false, poll the status route after poll_after_s. Quota is unchanged: the submit's reservation keeps counting toward the per-user daily and per-address hourly export caps for its full window, as a failed export's does, and a job its owner asked to cancel is never reused by a later submit, which reserves a new job. Webhook endpoints subscribed to export_job_cancelled receive it when the job reaches cancelled. An unknown job id, or a job owned by another account or submitted for another trader, answers 404 exactly as the status route does.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.CancelTraderExport(new CancelTraderExportRequest
    {
        Address = "some example string",
        JobId = 1L,
    });
    // TODO: Handle 'response' of type TraderExportJob
}
catch (ApiException<CancelTraderExportError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelTraderExportRequest](src/XinsiderCom0/Requests/Traders/CancelTraderExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TraderExportJob](src/XinsiderCom0/Models/TraderExportJob.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[CancelTraderExportError](src/XinsiderCom0/Errors/CancelTraderExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WhaleDatasetJob&gt; CancelWhaleDataset(CancelWhaleDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancel queued jobs immediately and request running jobs stop at their next safe point. Repeating cancel converges on the current state; cancellation after the completion fence leaves the artifact ready. Paid export scope; jobs are private to the credential owner. Shares the 20/day owner export quota and fair worker admission with trader exports; datasets also have a combined 5/hour quota. Three worker attempts, 24-hour retention, no partial download; cancellation consumes its reservation. Coverage is whale alerts, not all provider fills.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.CancelWhaleDataset(new CancelWhaleDatasetRequest { JobId = 1L });
    // TODO: Handle 'response' of type WhaleDatasetJob
}
catch (ApiException<CancelWhaleDatasetError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelWhaleDatasetRequest](src/XinsiderCom0/Requests/Traders/CancelWhaleDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WhaleDatasetJob](src/XinsiderCom0/Models/WhaleDatasetJob.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[CancelWhaleDatasetError](src/XinsiderCom0/Errors/CancelWhaleDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DownloadTraderExport(DownloadTraderExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Redirects (302) to a presigned URL lasting at most one hour and no later than the job's expires_at for the finished export file while the job status is 'ready' and expires_at has not passed. The file is gzip-compressed and served with the format's Content-Type (application/json, application/x-ndjson, or text/csv). Returns 400 while the job is queued, running, cancel_requested or reconciling (poll the status route first) and for a failed or cancelled job (submit a new export); returns 410 with error.code not_found and error.reason export_expired once the retention window has passed, less than one whole second remains when signing, or the file has been retired, so the redirect never points at a file that is gone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Traders.DownloadTraderExport(new DownloadTraderExportRequest
    {
        Address = "some example string",
        JobId = 1L,
    });
}
catch (ApiException<DownloadTraderExportError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DownloadTraderExportRequest](src/XinsiderCom0/Requests/Traders/DownloadTraderExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[DownloadTraderExportError](src/XinsiderCom0/Errors/DownloadTraderExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DownloadWhaleDataset(DownloadWhaleDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Download only a ready artifact; status handles failure and cancellation. Retired artifacts return 410 at serving time. Paid export scope; jobs are private to the credential owner. Shares the 20/day owner export quota and fair worker admission with trader exports; datasets also have a combined 5/hour quota. Three worker attempts, 24-hour retention, no partial download; cancellation consumes its reservation. Coverage is whale alerts, not all provider fills.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Traders.DownloadWhaleDataset(new DownloadWhaleDatasetRequest { JobId = 1L });
}
catch (ApiException<DownloadWhaleDatasetError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DownloadWhaleDatasetRequest](src/XinsiderCom0/Requests/Traders/DownloadWhaleDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[DownloadWhaleDatasetError](src/XinsiderCom0/Errors/DownloadWhaleDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1TraderPositionTimelineResponse&gt; GetPositionTimeline(GetPositionTimelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns stored Polymarket fills for one tracked trader in one market, newest first, with outcome-specific running_amount and running_avg_price including earlier stored fills before pagination. Stored fills start 2026-07-17; the timeline returns no fill before that date. The {address} segment accepts the same identity shapes as the plural alias: wallet, username, trd_-prefixed trader id, bare integer traders.id, or @username, resolved with precedence @username -> wallet -> trd_ -> integer -> username. A leading @ resolves the rest as a username only, which is how to reach an all-digit username that the integer rule reads as an id. Only warm-tier traders, the wallets we sync most often, are served; others return 404. The cumulative buy-weighted fill average is unchanged by sells. Split, merge, redemption and neg-risk activity are excluded; totals are not complete holdings or provider current-position avgPrice. Cursor-paginated; values stay stable across page sizes/cursors for unchanged source history.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetPositionTimeline(new GetPositionTimelineRequest
    {
        Address = "some example string",
        ConditionId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1TraderPositionTimelineResponse
}
catch (ApiException<GetPositionTimelineError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPositionTimelineRequest](src/XinsiderCom0/Requests/Traders/GetPositionTimelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TraderPositionTimelineResponse](src/XinsiderCom0/Models/ApiV1TraderPositionTimelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetPositionTimelineError](src/XinsiderCom0/Errors/GetPositionTimelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1TradersPositionTimelineResponse&gt; GetPositionTimelineById(GetPositionTimelineByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unified trader-timeline route (#4975). {trader} accepts all five identity shapes - 0x... wallet, username, trd_-prefixed trader id, bare integer id, and @username (a username lookup only, for all-digit usernames) - resolved by the single shared trader-identity resolver. Returns stored Polymarket fills for one tracked trader in one market, newest first, with server-computed running_amount and running_avg_price. Stored fills start 2026-07-17; the timeline returns no fill before that date. Only warm-tier traders, the wallets we sync most often, are tracked; other traders return 404. Response payload matches the singular GET /api/v1/trader/{address}/position-timeline route for the same (trader, market), except for the per-request meta.request_id. The prior integer-id-only variant is preserved: the same path now accepts every identity shape.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetPositionTimelineById(new GetPositionTimelineByIdRequest
    {
        Trader = "some example string",
        ConditionId = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1TradersPositionTimelineResponse
}
catch (ApiException<GetPositionTimelineByIdError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPositionTimelineByIdRequest](src/XinsiderCom0/Requests/Traders/GetPositionTimelineByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TradersPositionTimelineResponse](src/XinsiderCom0/Models/ApiV1TradersPositionTimelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetPositionTimelineByIdError](src/XinsiderCom0/Errors/GetPositionTimelineByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1TraderResponse&gt; GetTrader(GetTraderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a trader's grade (S through F), P&L, win rate, and optional strategy/category data. The path accepts either an Ethereum wallet address, a known trader username, or a trd_-prefixed trader ID emitted by this API. A wallet address this API does not track yet returns 200 with sync_status "unknown" instead of 404, so it can be polled. A value that is not a wallet address and matches no username or trader ID this API knows returns 404 not_found with error.param address; it is never echoed back as a trader address. The additive `stats.exact.total_volume` field carries a decimal string with unit, scale and basis metadata; parse it with decimal-safe arithmetic and keep the numeric twin for display. P&L and stats cover sports and esports markets only (#29830): `pnl.in_scope` (#27311) is the wallet's sports and esports record, the P&L the 0xinsider profile headlines, and `stats` counts the same markets. The wallet-wide `pnl.total`, `pnl.net_total`, `pnl.realized`, `pnl.exact`, `pnl.correction` and `stats.daily_win_rate` are deprecated and never sent since 2026-10-27; `pnl.unrealized` stays wallet-wide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetTrader(new GetTraderRequest { Address = "some example string" });
    // TODO: Handle 'response' of type ApiV1TraderResponse
}
catch (ApiException<GetTraderError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTraderRequest](src/XinsiderCom0/Requests/Traders/GetTraderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TraderResponse](src/XinsiderCom0/Models/ApiV1TraderResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetTraderError](src/XinsiderCom0/Errors/GetTraderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1TraderCategoriesResponse&gt; GetTraderCategoryRecords(GetTraderCategoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one wallet's win record in every canonical category it has a settled market in: wins, decided (wins plus losses) and the rate, per category, busiest category first. These are the same counts the Pick of the Day holder chips carry. The Esports record also carries games: the wallet's record in each esports title it has a settled market in (LoL, CS2, Dota 2, Valorant, ...), the same per-game record the holder chips and GET /api/v1/market/{condition_id}/holders name in category_win_rate_game, with the same counts, floor and status rule; the Esports row itself stays the whole bucket, which is what a chip falls back to when a game record is thin. The basis is every settled market at any position size, which is NOT the basis of category_strengths on GET /api/v1/trader/{address}?expand=categories: that breakdown keeps the 20 USD notional floor and the entry-price rule its ranks depend on, so the two legitimately differ, in both directions. Measured on production 2026-09-22 over the 122,497 wallet-category pairs with at least 20 decided markets on both bases: the floored rate was higher in 56.5% of pairs, lower in 34.5% and equal in 9.0%, median +0.6 points, p10 -4.6, p90 +9.8, and 14.0% of pairs differ by 10 points or more. Neither rate corrects the other. The difference is not only small positions: on a 1-in-250 wallet sample the same day, admitted markets won 56.6% while markets dropped by the notional floor alone won 45.2% and markets dropped by the entry-price rule alone won 48.7%. The two tables also run on different clocks, this one rebuilt daily and that breakdown updated incrementally, so a same-day read can differ on timing alone. A category or game with fewer than min_decided_for_win_rate decided markets keeps its counts and returns win_rate null with status not_enough_data, so a caller can apply its own sample rule. A category the wallet has no settled market in is omitted entirely, and so is a game: an absent entry means no record, never a 0% record. A resolved trader with no settled market returns an empty records array (HTTP 200); an unknown address returns 404. Sports and esports only (#27311): records cover sports and esports categories only, so a wallet whose settled markets are all elsewhere returns an empty records array.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetTraderCategoryRecords(new GetTraderCategoryRecordsRequest
    {
        Address = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1TraderCategoriesResponse
}
catch (ApiException<GetTraderCategoryRecordsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTraderCategoryRecordsRequest](src/XinsiderCom0/Requests/Traders/GetTraderCategoryRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TraderCategoriesResponse](src/XinsiderCom0/Models/ApiV1TraderCategoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetTraderCategoryRecordsError](src/XinsiderCom0/Errors/GetTraderCategoryRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1TraderContextResponse&gt; GetTraderContext(GetTraderContextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a single structured context object for one trader: the full trader profile (same shape as GET /api/v1/trader/{address}) plus a position_summary (sync coverage and realized/unrealized P&L rollups, with an as_of open-position freshness clock), the data_as_of freshness timestamp (the open-position data's latest /positions snapshot, else last completed sync; the snapshot advances only open positions, so resolved counts and win rate still date to the last full sync; native realized P&L follows its accounting snapshot), and a freshness_note describing the point-in-time snapshot semantics. The path accepts an Ethereum wallet address (0x...), a known trader username, or a trd_-prefixed trader ID emitted by this API. position_summary is omitted when the trader is not in the local database or native net economics is unavailable; realized fields remain numeric when present; a wallet address this API does not track yet returns 200 with sync_status 'unknown' on the nested trader (no 404), while a value that is not a wallet address and matches no username or trader ID this API knows returns 404 not_found with error.param address. Append .md to the path for the Markdown rendering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetTraderContext(new GetTraderContextRequest
    {
        Address = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1TraderContextResponse
}
catch (ApiException<GetTraderContextError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTraderContextRequest](src/XinsiderCom0/Requests/Traders/GetTraderContextRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TraderContextResponse](src/XinsiderCom0/Models/ApiV1TraderContextResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetTraderContextError](src/XinsiderCom0/Errors/GetTraderContextError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; GetTraderContextMarkdown(GetTraderContextMarkdownRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a single human- and LLM-readable Markdown briefing for one trader: identity, grade, P&L, position coverage, and freshness. The path accepts an Ethereum wallet address (0x...), a known trader username, or a trd_-prefixed trader ID emitted by this API. A wallet address this API does not track yet still returns 200 with a degraded 'not yet synced' document (no 404). A value that is not a wallet address and matches no username or trader ID this API knows returns 404 not_found with error.param address, as the JSON error envelope. The Markdown variant does not emit an ETag and does not support conditional requests; use the JSON variant (drop the .md suffix) for ETag/If-None-Match handling.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetTraderContextMarkdown(new GetTraderContextMarkdownRequest
    {
        Address = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<GetTraderContextMarkdownError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTraderContextMarkdownRequest](src/XinsiderCom0/Requests/Traders/GetTraderContextMarkdownRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetTraderContextMarkdownError](src/XinsiderCom0/Errors/GetTraderContextMarkdownError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1TraderExportResponse&gt; GetTraderExportSnapshot(GetTraderExportSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns export source-range, completeness, volume reconciliation, row-count estimate, and large-export policy for one trader. To download the full dataset programmatically, POST to this same path to submit an async export job (json | ndjson | csv), then poll the status route and follow the download route once ready.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetTraderExportSnapshot(new GetTraderExportSnapshotRequest
    {
        Address = "some example string",
    });
    // TODO: Handle 'response' of type ApiV1TraderExportResponse
}
catch (ApiException<GetTraderExportSnapshotError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTraderExportSnapshotRequest](src/XinsiderCom0/Requests/Traders/GetTraderExportSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TraderExportResponse](src/XinsiderCom0/Models/ApiV1TraderExportResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetTraderExportSnapshotError](src/XinsiderCom0/Errors/GetTraderExportSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TraderExportJob&gt; GetTraderExportStatus(GetTraderExportStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the job resource for a submitted export: status (queued | running | cancel_requested | reconcile_required | ready | failed | expired | cancelled), terminal, next_action and poll_after_s, the lifecycle timestamps, the retention window (expires_at) and, once the file is written, data_as_of and the artifact identity. A ready job past expires_at reads expired; a queued, running or reconciling job past expires_at reads failed. Work stops at retention safe points; completion and reconciliation cannot publish ready after expiry. The failure event carries failure_reason expired_before_completion and next_action resubmit; delivery never extends retention. A running job its owner cancelled reads cancel_requested until the worker stops, then cancelled. failed, cancelled and expired jobs stay readable for 48 hours, then 404.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetTraderExportStatus(new GetTraderExportStatusRequest
    {
        Address = "some example string",
        JobId = 1L,
    });
    // TODO: Handle 'response' of type TraderExportJob
}
catch (ApiException<GetTraderExportStatusError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTraderExportStatusRequest](src/XinsiderCom0/Requests/Traders/GetTraderExportStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TraderExportJob](src/XinsiderCom0/Models/TraderExportJob.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetTraderExportStatusError](src/XinsiderCom0/Errors/GetTraderExportStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1TraderGradeAtResponse&gt; GetTraderGradeAt(GetTraderGradeAtRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reads one trader's recorded grade at as_of from prospective visibility evidence. Before the first recorded observation, after deletion, or during a grade-transition gap, status is unknown and grade is null; a recorded ungraded trader instead has status ungraded. available_from is the first proven observation for this trader, not a claim that earlier grades can be reconstructed. observed_at is when the grade writer began the transition and published_by is the later confirmation that the row was committed, not an exact commit time. Older observations have null model_version, model_build_sha and source_observed_by; do not substitute a current grade or a dated ranking row. The requested event time, publication bounds and model provenance are separate. Use a grade only when status is graded. This is additive; the current-grade trader and leaderboard operations do not change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetTraderGradeAt(new GetTraderGradeAtRequest
    {
        Address = "some example string",
        AsOf = DateTimeOffset.Parse("2026-09-21T12:00:00Z"),
    });
    // TODO: Handle 'response' of type ApiV1TraderGradeAtResponse
}
catch (ApiException<GetTraderGradeAtError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTraderGradeAtRequest](src/XinsiderCom0/Requests/Traders/GetTraderGradeAtRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TraderGradeAtResponse](src/XinsiderCom0/Models/ApiV1TraderGradeAtResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetTraderGradeAtError](src/XinsiderCom0/Errors/GetTraderGradeAtError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1TraderPnlResponse&gt; GetTraderPnl(GetTraderPnlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a trader's sports and esports daily P&L time series and pre-derived stats: entries (daily realized P&L and its running sum), period stats (all/90d/30d/7d), monthly aggregation, per-year totals, the drawdown series, series_status, and realized, which reconciles the days with the wallet's Sports P&L (pnl.in_scope.realized_pnl on GET /api/v1/trader/{address}): the days plus realized.undated_pnl equal it. A day's daily_change is the realized P&L of the wallet's sports and esports markets dated to that UTC day, the resolution day for a settled market, else the last trade day. series_status pending means the series is not computed yet; its empty sections never mean zero. A resolved trader with no sports or esports day returns an empty structured object (HTTP 200), as does a wallet that traded no sports or esports market (series_status ready, realized null, freshness_at its last completed sync; since 2026-10-29, #30589, #30657) or that trades only combos and holds no single sports or esports market (the same; since 2026-10-29, #30637); an unknown address returns 404. Optional from/to and sections bound what comes back: from/to clip the two daily series (entries, drawdown) to an inclusive UTC date window, and sections names which of the five sections the body carries. A request that sends none of the three receives the whole object and no data.view. A body built with any of them carries data.view, which names the bounds, the sections applied, the size of the full series and the last daily point before the window; a section the request excluded is absent from data, not null or empty. stats, monthly and year_totals keep their full-period definitions whatever the window says, so an economic value never changes meaning because a chart asked for seven days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetTraderPnl(new GetTraderPnlRequest { Address = "some example string" });
    // TODO: Handle 'response' of type ApiV1TraderPnlResponse
}
catch (ApiException<GetTraderPnlError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTraderPnlRequest](src/XinsiderCom0/Requests/Traders/GetTraderPnlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1TraderPnlResponse](src/XinsiderCom0/Models/ApiV1TraderPnlResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetTraderPnlError](src/XinsiderCom0/Errors/GetTraderPnlError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WhaleDatasetJob&gt; GetWhaleDatasetStatus(GetWhaleDatasetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Read queued, running, cancel_requested, ready, failed, reconcile_required, expired or cancelled. Poll only while next_action is poll, after poll_after_s. Ready manifests contain count, content and compressed SHA-256, schema, filters, source, horizon, expiry and replay continuation. Deltas do not retain the finite time filter and can repeat rows; deduplicate by wt_ ID (payload.whale_alert_id when not expanded). This is an insertion feed, not update/delete CDC. Paid export scope; jobs are private to the credential owner. Shares the 20/day owner export quota and fair worker admission with trader exports; datasets also have a combined 5/hour quota. Three worker attempts, 24-hour retention, no partial download; cancellation consumes its reservation. Coverage is whale alerts, not all provider fills.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.GetWhaleDatasetStatus(new GetWhaleDatasetStatusRequest { JobId = 1L });
    // TODO: Handle 'response' of type WhaleDatasetJob
}
catch (ApiException<GetWhaleDatasetStatusError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWhaleDatasetStatusRequest](src/XinsiderCom0/Requests/Traders/GetWhaleDatasetStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WhaleDatasetJob](src/XinsiderCom0/Models/WhaleDatasetJob.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetWhaleDatasetStatusError](src/XinsiderCom0/Errors/GetWhaleDatasetStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TraderExportJob&gt; SubmitTraderExport(SubmitTraderExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues an async export of the trader's full dataset in the requested format (json default, ndjson, or csv) and returns the job resource. Poll the status route at poll_after_s until terminal is true, then follow the download route while status is 'ready' (until expires_at, 24 hours from submit). Reuse: without fresh=true, a live job for the same trader and format inside its retention window (queued, running, reconcile_required or ready) is returned with 200 instead of a new one, except a job its owner asked to cancel, which is never reused; its data_as_of says what its file is a snapshot of. With fresh=true only a queued job (which has not started reading) is reused; a running, reconciling or ready job is left alone and a new job is reserved, which consumes quota like any new job. Both decisions run under one per-account lock, so two concurrent submits cannot both reserve when one would have reused the other. Quotas are the per-user daily and per-address hourly export caps, keyed on the API key owner so an API key never widens its owner's quota. New full exports select one database read generation before delivery. JSON and NDJSON add export_metadata.generation (id, selected_at, consistency=repeatable_read, source_watermarks for positions, native P&L, categories and all matching trades), position_generation, provider_observations (provider values and observation/revision metadata), category_data_as_of, pnl_date_from/to, pnl_rows, pnl_row_limit (3650), markets_rows, markets_row_limit (50000), summary_basis and trades_basis. Summary counts cover all stored markets; the markets section retains its existing latest-activity 50000-row limit and P&L its earliest-3650-days limit. These are database consistency and section coverage facts, not a claim that providers observed every section simultaneously. CSV appends export_generation, export_selected_at and export_consistency columns. Downloaded objects also expose x-amz-meta-export-generation, x-amz-meta-export-selected-at, x-amz-meta-export-consistency, x-amz-meta-export-trades and x-amz-meta-export-provenance headers, including empty CSV files. Historical artifacts remain unchanged. Select CSV columns by name; JSON/NDJSON readers may ignore the additive fields. A read exceeding 600 seconds or an uncompressed artifact exceeding 2 GiB fails without publishing a partial file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.SubmitTraderExport(new SubmitTraderExportRequest
    {
        Address = "some example string",
    });
    // TODO: Handle 'response' of type TraderExportJob
}
catch (ApiException<SubmitTraderExportError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitTraderExportRequest](src/XinsiderCom0/Requests/Traders/SubmitTraderExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TraderExportJob](src/XinsiderCom0/Models/TraderExportJob.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[SubmitTraderExportError](src/XinsiderCom0/Errors/SubmitTraderExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WhaleDatasetJob&gt; SubmitWhaleDataset(SubmitWhaleDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Extract at most 1,000,000 rows and 256 MiB uncompressed; exceeding either bound fails the job and publishes no partial file. Window and filters freeze on admission; rows and source facts freeze on one worker database snapshot. NDJSON uses exact decimal strings, with no current grade or market enrichment. The manifest checkpoint includes already committed arrivals after to plus later/open writers, with intentional overlap. Paid export scope; jobs are private to the credential owner. Shares the 20/day owner export quota and fair worker admission with trader exports; datasets also have a combined 5/hour quota. Three worker attempts, 24-hour retention, no partial download; cancellation consumes its reservation. Coverage is whale alerts, not all provider fills. Sports and esports markets only (#27430): trades on any other market are left out of the file, and a condition_id naming such a market returns 404 not_found with error.reason market_out_of_scope before any job is reserved.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Traders.SubmitWhaleDataset(new SubmitWhaleDatasetRequest
    {
        Body = new ApiV1DatasetsWhaleTradesRequest
        {
            From = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            To = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        },
    });
    // TODO: Handle 'response' of type WhaleDatasetJob
}
catch (ApiException<SubmitWhaleDatasetError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitWhaleDatasetRequest](src/XinsiderCom0/Requests/Traders/SubmitWhaleDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WhaleDatasetJob](src/XinsiderCom0/Models/WhaleDatasetJob.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[SubmitWhaleDatasetError](src/XinsiderCom0/Errors/SubmitWhaleDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UsageApi

> Source: [UsageApi](src/XinsiderCom0/Api/UsageApi.cs)

<details>
<summary><code>Task&lt;Usage&gt; GetUsage(GetUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the authenticated caller sliding-window request budget, UTC-day usage and monthly quota. This control-plane endpoint remains available for a valid credential after paid data access lapses and does not increment the primary Redis rate-limit counter, monthly quota or API usage table; it shares a separate 100 reads/minute per-user inspection bucket with GET /api/v1/me. UTC-day totals use finalized quarter-hour rollups plus the disjoint raw interval through request time; unavailable rollup progress returns an error. Late accounting records retain their original UTC day when closed-period usage is read or the monthly budget is rebuilt. Current periods reflect persisted records and remain provisional; quota limits, prices and response fields are unchanged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UsageApi.GetUsage(new GetUsageRequest());
    // TODO: Handle 'response' of type Usage
}
catch (ApiException<GetUsageError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUsageRequest](src/XinsiderCom0/Requests/UsageApi/GetUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Usage](src/XinsiderCom0/Models/Usage.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetUsageError](src/XinsiderCom0/Errors/GetUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksApi

> Source: [WebhooksApi](src/XinsiderCom0/Api/WebhooksApi.cs)

<details>
<summary><code>Task&lt;ApiV1WebhooksRotateSecretActivateResponse&gt; ActivateWebhookSecret(ActivateWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Promotes the prepared signing secret to current, returns it once, and signs every delivery with both the new and previous secrets for one hour. Call retire after the receiver has completed its rollout. The current secret remains available through the existing immediate rotate-secret route for emergency replacement.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.ActivateWebhookSecret(new ActivateWebhookSecretRequest
    {
        Id = 1L,
        IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
    });
    // TODO: Handle 'response' of type ApiV1WebhooksRotateSecretActivateResponse
}
catch (ApiException<ActivateWebhookSecretError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivateWebhookSecretRequest](src/XinsiderCom0/Requests/WebhooksApi/ActivateWebhookSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksRotateSecretActivateResponse](src/XinsiderCom0/Models/ApiV1WebhooksRotateSecretActivateResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ActivateWebhookSecretError](src/XinsiderCom0/Errors/ActivateWebhookSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksResponseWithoutHasMore&gt; CreateWebhook(CreateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a pending HTTPS webhook destination. The response includes one-time signing_secret and verification.token values. Deliveries are not sent until the endpoint is verified, and verification requires the destination to answer 2xx to a signed webhook.verification challenge (see POST /api/v1/webhooks/{id}/verify). The subscribable event_types and their data payload shapes are described by GET /api/v1/webhooks/events; the per-endpoint delivery log is GET /api/v1/webhooks/{id}/deliveries. Export lifecycle event types (export_job_ready, export_job_failed, export_job_expired, export_job_cancelled) are delivered only to the API-key account that created the export and contain no download URL; use the authorized export status and download routes. Four subscribable event types are Pro-only and only deliver to API keys on an active Pro subscription. whale_trades_inserted is one of them, gated by the same SubscriberScope::InsiderOnly mechanism as the other three (each type carries its own LiveEventContract entry; they share the scope value). The other three: wallet_grade_changed (data: wallet, trader_id, old_grade, new_grade, direction (upgrade|downgrade), skill_index, final_score, date) fires on a Pass-2 grade transition; insider_radar_flag_raised (data: trade_id, wallet, trader_id, condition_id, suspicion_score, track, side (yes|no), size, price) fires the first time a trade's suspicion score crosses the radar flag threshold; sharp_money_flow_detected (data: condition_id, net_flow_usd, abs_net_flow_usd, dominant_side (yes|no), grade_floor (S|A|B|C|D|F), whale_trade_count, window) fires when a scheduled scanner detects ranked-trader net flow crossing a threshold (up or down) on a market, and smart_money_flow_detected is its deprecated spelling of the same event. live_sports_updated (data: event_slug, game_id, league, version, changed, observed_at, published_at, status, period, clock, live, ended, scores, series_format, snapshot_url) is ungated and fires as a bounded per-game pulse when a live game's scores, status, period or live/ended state moves: at most one delivery per game per 20 seconds, with a live or ended transition exempt from that interval, and the game clock alone never firing one. version is a durable per-game ordinal, changed lists the material fields that moved since that game's previous delivered pulse, and snapshot_url is where to re-read the whole game after a gap. Delivery signing: each delivery request carries one or more HMAC-SHA256 signatures in the x-0xinsider-signature header as comma-separated v1= candidates. During staged rotation, the current and previous signing secrets are both signed for one hour; while 0xinsider rotates the key every signing secret is derived from, each also signs under the previous key, so the secret you hold keeps verifying. Up to four candidates; accept any valid candidate. Each candidate is HMAC-SHA256(signing_secret, "."). The signed is sent separately as x-0xinsider-timestamp (unix seconds). To verify a delivery: read x-0xinsider-timestamp, reject it if it differs from the current time by more than 300 seconds, recompute each candidate over "." with the active secrets, and compare using a constant-time comparison. Each delivery also carries x-0xinsider-event-id, x-0xinsider-event-type, x-0xinsider-delivery-id, and x-0xinsider-delivery-attempt headers. Retries and disabling: ordinary transient delivery failures use stable jitter between half and the existing 60, 120, 240, 480, 960, 1920 and 3600-second upper bounds (retry_policy.retry_horizon_seconds = 7380); on 408, 429, or 5xx, a valid Retry-After delta-seconds or HTTP-date replaces that one wait and is clamped to 60–3600 seconds, while missing, malformed, past, or non-retryable-response hints use the ordinary schedule. The delivery still has eight attempts (retry_policy.max_attempts), and an eighth failure becomes dead_letter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.CreateWebhook(new CreateWebhookOperationRequest
    {
        IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
        Body = new CreateWebhookRequest
        {
            Name = "Production webhook",
            Url = "https://example.com/0xinsider/webhook",
            EventTypes = [WebhookEventType.WhaleTradesInserted],
        },
    });
    // TODO: Handle 'response' of type ApiV1WebhooksResponseWithoutHasMore
}
catch (ApiException<CreateWebhookError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWebhookOperationRequest](src/XinsiderCom0/Requests/WebhooksApi/CreateWebhookOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksResponseWithoutHasMore](src/XinsiderCom0/Models/ApiV1WebhooksResponseWithoutHasMore.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[CreateWebhookError](src/XinsiderCom0/Errors/CreateWebhookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksVerificationAttemptsResponse&gt; CreateWebhookVerificationAttempt(CreateWebhookVerificationAttemptOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Additive asynchronous consent flow; the legacy POST /verify keeps its synchronous 200/422 behavior and retry policy. Commits one durable attempt and returns 202 without awaiting DNS or the receiver. Send the original verification_token. Optional Idempotency-Key replays the original admission response for the same endpoint/token identity; a changed request returns 422 and an in-flight matching key returns 409. Different keys for the same token revision recover the same attempt, including terminal attempts, without new receiver work. Poll status_url for current state; 202 is admission, not activation. A supervised worker sends the existing signed webhook.verification body with an additional verification_attempt_id and x-0xinsider-verification-attempt header, stable across at-least-once retries. Verify the timestamp/raw-body HMAC and answer 2xx. DNS is public-address-pinned; redirects and proxies are refused and response bodies are not read. Timeout/transport/429/5xx failures retry at most 4 attempts, with 5/15/45-second waits, until the earlier token deadline or 15-minute horizon. Other receiver statuses and URL/security refusals are terminal. Activation requires current owner eligibility, endpoint/token/URL/signing identity, unexpired attempt/token and valid lease. Configuration changes or disable/delete cancel obsolete work. Terminal ciphertext is erased; status exposes no token, signing secret, address or receiver body. History is available for 7 days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.CreateWebhookVerificationAttempt(
        new CreateWebhookVerificationAttemptOperationRequest
        {
            Id = 1L,
            IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
            Body = new CreateWebhookVerificationAttemptRequest { VerificationToken = "whv_example" },
        });
    // TODO: Handle 'response' of type ApiV1WebhooksVerificationAttemptsResponse
}
catch (ApiException<CreateWebhookVerificationAttemptError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWebhookVerificationAttemptOperationRequest](src/XinsiderCom0/Requests/WebhooksApi/CreateWebhookVerificationAttemptOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksVerificationAttemptsResponse](src/XinsiderCom0/Models/ApiV1WebhooksVerificationAttemptsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[CreateWebhookVerificationAttemptError](src/XinsiderCom0/Errors/CreateWebhookVerificationAttemptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksResponseWithoutHasMore&gt; DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Soft-deletes a webhook destination owned by the authenticated API key user. Existing delivery audit rows remain retained.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.DeleteWebhook(new DeleteWebhookRequest
    {
        Id = 1L,
        IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
    });
    // TODO: Handle 'response' of type ApiV1WebhooksResponseWithoutHasMore
}
catch (ApiException<DeleteWebhookError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebhookRequest](src/XinsiderCom0/Requests/WebhooksApi/DeleteWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksResponseWithoutHasMore](src/XinsiderCom0/Models/ApiV1WebhooksResponseWithoutHasMore.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[DeleteWebhookError](src/XinsiderCom0/Errors/DeleteWebhookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksResponseWithoutHasMore&gt; GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one webhook destination owned by the authenticated API key user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetWebhook(new GetWebhookRequest { Id = 1L });
    // TODO: Handle 'response' of type ApiV1WebhooksResponseWithoutHasMore
}
catch (ApiException<GetWebhookError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhookRequest](src/XinsiderCom0/Requests/WebhooksApi/GetWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksResponseWithoutHasMore](src/XinsiderCom0/Models/ApiV1WebhooksResponseWithoutHasMore.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetWebhookError](src/XinsiderCom0/Errors/GetWebhookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksVerificationAttemptsResponse&gt; GetWebhookVerificationAttempt(GetWebhookVerificationAttemptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fresh primary-database status for one attempt owned by the authenticated account and webhook. queued/running means consent is pending; only verified activates the unchanged endpoint after receiver 2xx. failed/cancelled/expired are terminal. Polling never issues a challenge or restarts work. At expiry the read reports expired immediately, even before the worker persists expiry. A missing, deleted or cross-owner endpoint/attempt returns 404. Outcomes and actual HTTP status are sanitized; no token, ciphertext, signing secret, destination address or receiver response body is returned. Terminal history is retained for 7 days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetWebhookVerificationAttempt(new GetWebhookVerificationAttemptRequest
    {
        Id = 1L,
        AttemptId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV1WebhooksVerificationAttemptsResponse
}
catch (ApiException<GetWebhookVerificationAttemptError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhookVerificationAttemptRequest](src/XinsiderCom0/Requests/WebhooksApi/GetWebhookVerificationAttemptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksVerificationAttemptsResponse](src/XinsiderCom0/Models/ApiV1WebhooksVerificationAttemptsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[GetWebhookVerificationAttemptError](src/XinsiderCom0/Errors/GetWebhookVerificationAttemptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksDeliveriesResponse&gt; ListWebhookDeliveries(ListWebhookDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Recent delivery attempts for one webhook destination owned by the authenticated API key user, newest first, with opaque cursor pagination. Returns 404 (identical to an unknown id) when the endpoint is not owned by the caller, so a non-owner cannot tell an owned-but-empty log apart from someone else's endpoint. Delivery rows omit the request body and signing secret. next_attempt_at is when a pending or retry delivery is next attempted; retry_schedule_reason says whether the queue is following receiver_retry_after, transient_failure, permanent_or_auth_failure, manual_redelivery, or configuration_changed; both are null while an attempt is in flight and once the delivery is delivered or dead_letter. A delivery keeps the existing eight-attempt budget, endpoint failure budget, fairness limits, and ordinary 7380-second upper-bound schedule; see POST /api/v1/webhooks for the bounded Retry-After policy. Resend a dead_letter delivery with POST /api/v1/webhooks/{id}/deliveries/{delivery_id}/redeliver.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.ListWebhookDeliveries(new ListWebhookDeliveriesRequest { Id = 1L });
    // TODO: Handle 'response' of type ApiV1WebhooksDeliveriesResponse
}
catch (ApiException<ListWebhookDeliveriesError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhookDeliveriesRequest](src/XinsiderCom0/Requests/WebhooksApi/ListWebhookDeliveriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksDeliveriesResponse](src/XinsiderCom0/Models/ApiV1WebhooksDeliveriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListWebhookDeliveriesError](src/XinsiderCom0/Errors/ListWebhookDeliveriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksEventsResponse&gt; ListWebhookEvents(ListWebhookEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Self-describing catalog of every webhook event type: its description, data payload shape, and whether it is active (has a firing producer) or dormant (subscribable but not yet delivered; no event type is dormant today). The catalog is identical for every authenticated key and exposes no owner-scoped data. Pro-only event types (large_trades_inserted, whale_trades_inserted, wallet_grade_changed, suspicious_trade_flagged, insider_radar_flag_raised, sharp_money_flow_detected, smart_money_flow_detected) appear in the catalog but only deliver to API keys on an active Pro subscription. Export lifecycle event types (export_job_ready, export_job_failed, export_job_expired, export_job_cancelled) are owner-scoped to the API-key account that created the export and contain no download URL; use the authorized export status and download routes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.ListWebhookEvents(new ListWebhookEventsRequest());
    // TODO: Handle 'response' of type ApiV1WebhooksEventsResponse
}
catch (ApiException<ListWebhookEventsError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhookEventsRequest](src/XinsiderCom0/Requests/WebhooksApi/ListWebhookEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksEventsResponse](src/XinsiderCom0/Models/ApiV1WebhooksEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListWebhookEventsError](src/XinsiderCom0/Errors/ListWebhookEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksResponse&gt; ListWebhooks(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns webhook destinations owned by the authenticated API key user. Deleted endpoints are omitted; an endpoint paused with PATCH or disabled after consecutive failures is listed with status disabled. Subscribable event_types and their payload shapes are described by GET /api/v1/webhooks/events. Export lifecycle event types (export_job_ready, export_job_failed, export_job_expired, export_job_cancelled) are delivered only to the API-key account that created the export and contain no download URL; use the authorized export status and download routes. Four subscribable event types are Pro-only and only deliver to API keys on an active Pro subscription. whale_trades_inserted is one of them, gated by the same SubscriberScope::InsiderOnly mechanism as the other three (each type carries its own LiveEventContract entry; they share the scope value). The other three: wallet_grade_changed (data: wallet, trader_id, old_grade, new_grade, direction (upgrade|downgrade), skill_index, final_score, date) fires on a Pass-2 grade transition; insider_radar_flag_raised (data: trade_id, wallet, trader_id, condition_id, suspicion_score, track, side (yes|no), size, price) fires the first time a trade's suspicion score crosses the radar flag threshold; sharp_money_flow_detected (data: condition_id, net_flow_usd, abs_net_flow_usd, dominant_side (yes|no), grade_floor (S|A|B|C|D|F), whale_trade_count, window) fires when a scheduled scanner detects ranked-trader net flow crossing a threshold (up or down) on a market, and smart_money_flow_detected is its deprecated spelling of the same event. live_sports_updated (data: event_slug, game_id, league, version, changed, observed_at, published_at, status, period, clock, live, ended, scores, series_format, snapshot_url) is ungated and fires as a bounded per-game pulse when a live game's scores, status, period or live/ended state moves: at most one delivery per game per 20 seconds, with a live or ended transition exempt from that interval, and the game clock alone never firing one. version is a durable per-game ordinal, changed lists the material fields that moved since that game's previous delivered pulse, and snapshot_url is where to re-read the whole game after a gap.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.ListWebhooks(new ListWebhooksRequest());
    // TODO: Handle 'response' of type ApiV1WebhooksResponse
}
catch (ApiException<ListWebhooksError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhooksRequest](src/XinsiderCom0/Requests/WebhooksApi/ListWebhooksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksResponse](src/XinsiderCom0/Models/ApiV1WebhooksResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[ListWebhooksError](src/XinsiderCom0/Errors/ListWebhooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksRotateSecretPrepareResponse&gt; PrepareWebhookSecret(PrepareWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a pending signing secret while the current secret remains active. Deploy the returned one-time signing_secret to the receiver before calling activate. The response exposes secret_rotation.status=pending; an existing pending secret is returned again so a lost response can be recovered safely.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.PrepareWebhookSecret(new PrepareWebhookSecretRequest
    {
        Id = 1L,
        IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
    });
    // TODO: Handle 'response' of type ApiV1WebhooksRotateSecretPrepareResponse
}
catch (ApiException<PrepareWebhookSecretError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PrepareWebhookSecretRequest](src/XinsiderCom0/Requests/WebhooksApi/PrepareWebhookSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksRotateSecretPrepareResponse](src/XinsiderCom0/Models/ApiV1WebhooksRotateSecretPrepareResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[PrepareWebhookSecretError](src/XinsiderCom0/Errors/PrepareWebhookSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksDeliveriesRedeliverResponse&gt; RedeliverWebhookDelivery(RedeliverWebhookDeliveryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one dead_letter delivery to the delivery queue with a fresh attempt budget: status becomes pending, attempt_count resets to 0, and next_attempt_at is now, so the delivery worker claims it like any queued delivery, under the same per-owner and per-origin concurrency limits. Use it after a failed delivery exhausts its retries, or after re-enabling an endpoint whose queued deliveries were dead-lettered when it was disabled: PATCH /api/v1/webhooks/{id} {"enabled": true} resends nothing by itself. The resend is signed with the endpoint's current signing secret and sent to its current URL, and keeps the delivery's event_id and idempotency-key header, so a receiver that already processed the event can deduplicate it; x-0xinsider-delivery-attempt starts again at 1. last_response_status and last_error keep the previous failure until the next attempt records its own. Returns 409 when the delivery is already delivered or still queued (pending, retry, or processing), or when the endpoint would not receive it (disabled, not verified, or no longer subscribed to the delivery's event_type); error.message names the step that lets the same request succeed. Returns 404 for an endpoint or delivery the caller does not own, including a delivery removed by the seven-day retention of delivered and dead_letter history.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.RedeliverWebhookDelivery(new RedeliverWebhookDeliveryRequest
    {
        Id = 1L,
        DeliveryId = 1L,
        IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
    });
    // TODO: Handle 'response' of type ApiV1WebhooksDeliveriesRedeliverResponse
}
catch (ApiException<RedeliverWebhookDeliveryError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RedeliverWebhookDeliveryRequest](src/XinsiderCom0/Requests/WebhooksApi/RedeliverWebhookDeliveryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksDeliveriesRedeliverResponse](src/XinsiderCom0/Models/ApiV1WebhooksDeliveriesRedeliverResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[RedeliverWebhookDeliveryError](src/XinsiderCom0/Errors/RedeliverWebhookDeliveryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksRotateSecretRetireResponse&gt; RetireWebhookSecret(RetireWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ends the one-hour dual-signature overlap and removes the previous signing secret from future delivery authorization. Call this after the receiver accepts the activated secret. The operation is idempotent and does not return signing_secret.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.RetireWebhookSecret(new RetireWebhookSecretRequest
    {
        Id = 1L,
        IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
    });
    // TODO: Handle 'response' of type ApiV1WebhooksRotateSecretRetireResponse
}
catch (ApiException<RetireWebhookSecretError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetireWebhookSecretRequest](src/XinsiderCom0/Requests/WebhooksApi/RetireWebhookSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksRotateSecretRetireResponse](src/XinsiderCom0/Models/ApiV1WebhooksRotateSecretRetireResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[RetireWebhookSecretError](src/XinsiderCom0/Errors/RetireWebhookSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksRotateSecretResponse&gt; RotateWebhookSecret(RotateWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rotates the endpoint signing secret and returns the new signing_secret once in the response. Returns 409 with error.reason=webhook_delivery_in_progress while a live delivery freezes the current signing nonce; retry after it completes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.RotateWebhookSecret(new RotateWebhookSecretRequest
    {
        Id = 1L,
        IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
    });
    // TODO: Handle 'response' of type ApiV1WebhooksRotateSecretResponse
}
catch (ApiException<RotateWebhookSecretError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RotateWebhookSecretRequest](src/XinsiderCom0/Requests/WebhooksApi/RotateWebhookSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksRotateSecretResponse](src/XinsiderCom0/Models/ApiV1WebhooksRotateSecretResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[RotateWebhookSecretError](src/XinsiderCom0/Errors/RotateWebhookSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksResponseWithoutHasMore&gt; UpdateWebhook(UpdateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates name, HTTPS URL, event types, or enabled state. URL changes force pending_verification and return a new verification token; the new destination must answer 2xx to the signed webhook.verification challenge before deliveries resume. A URL change returns 409 with error.reason=webhook_delivery_in_progress while this destination has an active delivery; retry the same mutation after that request completes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.UpdateWebhook(new UpdateWebhookOperationRequest
    {
        Id = 1L,
        IdempotencyKey = "wh_idem_01HX7Y9ZQ4K7Z0Q2E4N6A8C1BF",
        Body = new UpdateWebhookRequest { Name = "Updated webhook", Enabled = true },
    });
    // TODO: Handle 'response' of type ApiV1WebhooksResponseWithoutHasMore
}
catch (ApiException<UpdateWebhookError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWebhookOperationRequest](src/XinsiderCom0/Requests/WebhooksApi/UpdateWebhookOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksResponseWithoutHasMore](src/XinsiderCom0/Models/ApiV1WebhooksResponseWithoutHasMore.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[UpdateWebhookError](src/XinsiderCom0/Errors/UpdateWebhookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV1WebhooksVerifyResponse&gt; VerifyWebhook(VerifyWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates a pending webhook destination. Two conditions must both hold: the one-time verification token matches and has not expired, AND the destination answers 2xx to a signed challenge this operation POSTs to the endpoint's stored url. The challenge body is {"type":"webhook.verification","token":"","webhook_id":}. It carries x-0xinsider-event-type: webhook.verification plus the same x-0xinsider-timestamp and x-0xinsider-signature headers a delivery carries, signed with that endpoint's signing_secret, so verify it exactly as you verify a delivery. Answer any 2xx within 10 seconds; the challenge response body is never read, and the challenge follows no redirects. A status outside 2xx, no answer within 10 seconds, or a url that does not resolve to a publicly routable address leaves status at pending_verification and returns 422. The token alone never activates an endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.VerifyWebhook(new VerifyWebhookOperationRequest
    {
        Id = 1L,
        Body = new VerifyWebhookRequest { VerificationToken = "whv_example" },
    });
    // TODO: Handle 'response' of type ApiV1WebhooksVerifyResponse
}
catch (ApiException<VerifyWebhookError> ex)
{
    if (ex.Error.TryGetApiErrorModel(out var error))
    {
        // TODO: Handle 'error' of type ApiErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyWebhookOperationRequest](src/XinsiderCom0/Requests/WebhooksApi/VerifyWebhookOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV1WebhooksVerifyResponse](src/XinsiderCom0/Models/ApiV1WebhooksVerifyResponse.cs)</code>

**OnError**: <code>[ApiException](src/XinsiderCom0/Core/Exceptions/ApiException.cs)&lt;[VerifyWebhookError](src/XinsiderCom0/Errors/VerifyWebhookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

