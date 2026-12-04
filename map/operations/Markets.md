<!-- Generated file — do not edit; regenerated with the SDK. -->

# Markets — operations

Accessor: `client.Markets` · Source: `src/XinsiderCom0/Api/Markets.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetMarketFlow

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `BatchGetMarketFlow(BatchGetMarketFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV1MarketsFlowBatchResponse`
- **Error**: `ApiException<BatchGetMarketFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 413, 415, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetMarketFlowRequest` | `src/XinsiderCom0/Requests/Markets/BatchGetMarketFlowRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketsFlowBatchRequest` | `src/XinsiderCom0/Models/ApiV1MarketsFlowBatchRequest.cs` |
| `ApiV1MarketsFlowBatchResponse` | `src/XinsiderCom0/Models/ApiV1MarketsFlowBatchResponse.cs` |
| `BatchGetMarketFlowError` | `src/XinsiderCom0/Errors/BatchGetMarketFlowError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### BatchGetMarketIntel

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `BatchGetMarketIntel(BatchGetMarketIntelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV1MarketsIntelBatchResponse`
- **Error**: `ApiException<BatchGetMarketIntelError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 413, 415, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetMarketIntelRequest` | `src/XinsiderCom0/Requests/Markets/BatchGetMarketIntelRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketsIntelBatchRequest` | `src/XinsiderCom0/Models/ApiV1MarketsIntelBatchRequest.cs` |
| `ApiV1MarketsIntelBatchResponse` | `src/XinsiderCom0/Models/ApiV1MarketsIntelBatchResponse.cs` |
| `BatchGetMarketIntelError` | `src/XinsiderCom0/Errors/BatchGetMarketIntelError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ExploreMarkets

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ExploreMarkets(ExploreMarketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `category` ← `Category`, `status` ← `Status`, `platform` ← `Platform`, `sort` ← `Sort`, `cursor` ← `Cursor`, `limit` ← `Limit`, `q` ← `Q`
- **Returns**: `ApiV1MarketsExploreResponse`
- **Error**: `ApiException<ExploreMarketsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExploreMarketsRequest` | `src/XinsiderCom0/Requests/Markets/ExploreMarketsRequest.cs` |
| `StatusActiveAll` | `src/XinsiderCom0/Models/Enums/StatusActiveAll.cs` |
| `Platform0XinsiderComMarketsApi` | `src/XinsiderCom0/Models/Enums/Platform0XinsiderComMarketsApi.cs` |
| `Sort0XinsiderComMarketsApi` | `src/XinsiderCom0/Models/Enums/Sort0XinsiderComMarketsApi.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketsExploreResponse` | `src/XinsiderCom0/Models/ApiV1MarketsExploreResponse.cs` |
| `ExploreMarketsError` | `src/XinsiderCom0/Errors/ExploreMarketsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetEdgeHunter

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetEdgeHunter(GetEdgeHunterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `view` ← `View`, `category` ← `Category`, `cohort` ← `Cohort`, `admission` ← `Admission`, `min_grade` ← `MinGrade`, `limit` ← `Limit`, `cursor` ← `Cursor`, `horizon_hours` ← `HorizonHours`, `kind` ← `Kind`, `sports` ← `Sports`, `leagues` ← `Leagues`, `market_types` ← `MarketTypes`, `condition_ids` ← `ConditionIds`, `event_slugs` ← `EventSlugs`, `series_slugs` ← `SeriesSlugs`
- **Returns**: `ApiV1EdgeHunterResponse`
- **Error**: `ApiException<GetEdgeHunterError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEdgeHunterRequest` | `src/XinsiderCom0/Requests/Markets/GetEdgeHunterRequest.cs` |
| `View` | `src/XinsiderCom0/Models/Enums/View.cs` |
| `CohortGetEdgeHunter` | `src/XinsiderCom0/Models/Enums/CohortGetEdgeHunter.cs` |
| `AdmissionGetEdgeHunter` | `src/XinsiderCom0/Models/Enums/AdmissionGetEdgeHunter.cs` |
| `MinGradeVariantEjgovv` | `src/XinsiderCom0/Models/Enums/MinGradeVariantEjgovv.cs` |
| `KindSports` | `src/XinsiderCom0/Models/Enums/KindSports.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1EdgeHunterResponse` | `src/XinsiderCom0/Models/AnyOf/ApiV1EdgeHunterResponse.cs` |
| `GetEdgeHunterError` | `src/XinsiderCom0/Errors/GetEdgeHunterError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetMarketCandles

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetMarketCandles(GetMarketCandlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConditionId`
- **Query params (wire ← C#)**: `resolution` ← `Resolution`, `from` ← `From`, `to` ← `To`
- **Returns**: `ApiV1MarketCandlesResponse`
- **Error**: `ApiException<GetMarketCandlesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketCandlesRequest` | `src/XinsiderCom0/Requests/Markets/GetMarketCandlesRequest.cs` |
| `ResolutionGetMarketCandles` | `src/XinsiderCom0/Models/Enums/ResolutionGetMarketCandles.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketCandlesResponse` | `src/XinsiderCom0/Models/ApiV1MarketCandlesResponse.cs` |
| `GetMarketCandlesError` | `src/XinsiderCom0/Errors/GetMarketCandlesError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetMarketContextMarkdown

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetMarketContextMarkdown(GetMarketContextMarkdownRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConditionId`
- **Returns**: `string`
- **Error**: `ApiException<GetMarketContextMarkdownError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketContextMarkdownRequest` | `src/XinsiderCom0/Requests/Markets/GetMarketContextMarkdownRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `GetMarketContextMarkdownError` | `src/XinsiderCom0/Errors/GetMarketContextMarkdownError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetMarketFlow

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetMarketFlow(GetMarketFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConditionId`
- **Query params (wire ← C#)**: `timeframe` ← `Timeframe`
- **Returns**: `ApiV1MarketFlowResponse`
- **Error**: `ApiException<GetMarketFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketFlowRequest` | `src/XinsiderCom0/Requests/Markets/GetMarketFlowRequest.cs` |
| `Timeframe` | `src/XinsiderCom0/Models/Enums/Timeframe.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketFlowResponse` | `src/XinsiderCom0/Models/ApiV1MarketFlowResponse.cs` |
| `GetMarketFlowError` | `src/XinsiderCom0/Errors/GetMarketFlowError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetMarketHolders

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetMarketHolders(GetMarketHoldersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConditionId`
- **Query params (wire ← C#)**: `outcome` ← `Outcome`, `min_grade` ← `MinGrade`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiV1MarketHoldersResponse`
- **Error**: `ApiException<GetMarketHoldersError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketHoldersRequest` | `src/XinsiderCom0/Requests/Markets/GetMarketHoldersRequest.cs` |
| `OutcomeGetMarketHolders` | `src/XinsiderCom0/Models/Enums/OutcomeGetMarketHolders.cs` |
| `MinGradeVariantEjgovv` | `src/XinsiderCom0/Models/Enums/MinGradeVariantEjgovv.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketHoldersResponse` | `src/XinsiderCom0/Models/ApiV1MarketHoldersResponse.cs` |
| `GetMarketHoldersError` | `src/XinsiderCom0/Errors/GetMarketHoldersError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetMarketIntel

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetMarketIntel(GetMarketIntelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConditionId`
- **Query params (wire ← C#)**: `timeframe` ← `Timeframe`
- **Returns**: `ApiV1MarketIntelResponse`
- **Error**: `ApiException<GetMarketIntelError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketIntelRequest` | `src/XinsiderCom0/Requests/Markets/GetMarketIntelRequest.cs` |
| `Timeframe` | `src/XinsiderCom0/Models/Enums/Timeframe.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketIntelResponse` | `src/XinsiderCom0/Models/ApiV1MarketIntelResponse.cs` |
| `GetMarketIntelError` | `src/XinsiderCom0/Errors/GetMarketIntelError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetMarketSnapshot

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetMarketSnapshot(GetMarketSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConditionId`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `expand` ← `ExpandQuery`
- **Returns**: `ApiV1MarketSnapshotResponse`
- **Error**: `ApiException<GetMarketSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketSnapshotRequest` | `src/XinsiderCom0/Requests/Markets/GetMarketSnapshotRequest.cs` |
| `Expand0XinsiderComMarketsApi` | `src/XinsiderCom0/Models/Enums/Expand0XinsiderComMarketsApi.cs` |
| `ExpandGetMarketSnapshot` | `src/XinsiderCom0/Models/Enums/ExpandGetMarketSnapshot.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketSnapshotResponse` | `src/XinsiderCom0/Models/ApiV1MarketSnapshotResponse.cs` |
| `GetMarketSnapshotError` | `src/XinsiderCom0/Errors/GetMarketSnapshotError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListPreGameSideObservations

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPreGameSideObservations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPreGameSideObservationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 410, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPreGameSideObservationsError` | `src/XinsiderCom0/Errors/ListPreGameSideObservationsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListPreGameSides

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPreGameSides(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPreGameSidesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 410, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPreGameSidesError` | `src/XinsiderCom0/Errors/ListPreGameSidesError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListSharpMoneyFlows

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListSharpMoneyFlows(ListSharpMoneyFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `timeframe` ← `Timeframe`, `limit` ← `Limit`, `cursor` ← `Cursor`, `category` ← `Category`, `platform` ← `Platform`, `min_grade` ← `MinGrade`, `direction` ← `Direction`
- **Returns**: `ApiV1MarketsSharpMoneyFlowsResponse`
- **Error**: `ApiException<ListSharpMoneyFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSharpMoneyFlowsRequest` | `src/XinsiderCom0/Requests/Markets/ListSharpMoneyFlowsRequest.cs` |
| `Timeframe` | `src/XinsiderCom0/Models/Enums/Timeframe.cs` |
| `PlatformAll` | `src/XinsiderCom0/Models/Enums/PlatformAll.cs` |
| `MinGradeC` | `src/XinsiderCom0/Models/Enums/MinGradeC.cs` |
| `Direction` | `src/XinsiderCom0/Models/Enums/Direction.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketsSharpMoneyFlowsResponse` | `src/XinsiderCom0/Models/ApiV1MarketsSharpMoneyFlowsResponse.cs` |
| `ListSharpMoneyFlowsError` | `src/XinsiderCom0/Errors/ListSharpMoneyFlowsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListSmartMoneyFlows

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListSmartMoneyFlows(ListSmartMoneyFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `timeframe` ← `Timeframe`, `limit` ← `Limit`, `cursor` ← `Cursor`, `category` ← `Category`, `platform` ← `Platform`, `min_grade` ← `MinGrade`, `direction` ← `Direction`
- **Returns**: `ApiV1MarketsSmartMoneyFlowsResponse`
- **Error**: `ApiException<ListSmartMoneyFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSmartMoneyFlowsRequest` | `src/XinsiderCom0/Requests/Markets/ListSmartMoneyFlowsRequest.cs` |
| `Timeframe` | `src/XinsiderCom0/Models/Enums/Timeframe.cs` |
| `PlatformAll` | `src/XinsiderCom0/Models/Enums/PlatformAll.cs` |
| `MinGradeC` | `src/XinsiderCom0/Models/Enums/MinGradeC.cs` |
| `Direction` | `src/XinsiderCom0/Models/Enums/Direction.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketsSmartMoneyFlowsResponse` | `src/XinsiderCom0/Models/ApiV1MarketsSmartMoneyFlowsResponse.cs` |
| `ListSmartMoneyFlowsError` | `src/XinsiderCom0/Errors/ListSmartMoneyFlowsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListSportsEdgeObservations

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListSportsEdgeObservations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListSportsEdgeObservationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 410, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSportsEdgeObservationsError` | `src/XinsiderCom0/Errors/ListSportsEdgeObservationsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListSportsEdgeSignals

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListSportsEdgeSignals(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListSportsEdgeSignalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 410, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSportsEdgeSignalsError` | `src/XinsiderCom0/Errors/ListSportsEdgeSignalsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### SearchMarkets

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `SearchMarkets(SearchMarketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`, `cursor` ← `Cursor`, `status` ← `Status`, `category` ← `Category`
- **Returns**: `ApiV1MarketsSearchResponse`
- **Error**: `ApiException<SearchMarketsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchMarketsRequest` | `src/XinsiderCom0/Requests/Markets/SearchMarketsRequest.cs` |
| `StatusActiveAll` | `src/XinsiderCom0/Models/Enums/StatusActiveAll.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1MarketsSearchResponse` | `src/XinsiderCom0/Models/ApiV1MarketsSearchResponse.cs` |
| `SearchMarketsError` | `src/XinsiderCom0/Errors/SearchMarketsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

