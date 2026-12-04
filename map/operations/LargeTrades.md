<!-- Generated file — do not edit; regenerated with the SDK. -->

# LargeTrades — operations

Accessor: `client.LargeTrades` · Source: `src/XinsiderCom0/Api/LargeTrades.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLargeTrade

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetLargeTrade(GetLargeTradeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1LargeTradesResponseGetLargeTrade`
- **Error**: `ApiException<GetLargeTradeError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLargeTradeRequest` | `src/XinsiderCom0/Requests/LargeTrades/GetLargeTradeRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1LargeTradesResponseGetLargeTrade` | `src/XinsiderCom0/Models/ApiV1LargeTradesResponseGetLargeTrade.cs` |
| `GetLargeTradeError` | `src/XinsiderCom0/Errors/GetLargeTradeError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetWhaleTrade

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetWhaleTrade(GetWhaleTradeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1WhaleTradesResponseGetWhaleTrade`
- **Error**: `ApiException<GetWhaleTradeError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWhaleTradeRequest` | `src/XinsiderCom0/Requests/LargeTrades/GetWhaleTradeRequest.cs` |
| `ApiV1WhaleTradesResponseGetWhaleTrade` | `src/XinsiderCom0/Models/ApiV1WhaleTradesResponseGetWhaleTrade.cs` |
| `GetWhaleTradeError` | `src/XinsiderCom0/Errors/GetWhaleTradeError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListLargeTradeCounterpartyExecutions

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListLargeTradeCounterpartyExecutions(ListLargeTradeCounterpartyExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `SnapshotId`
- **Query params (wire ← C#)**: `snapshot_id` ← `SnapshotId`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiV1LargeTradesCounterpartiesExecutionsResponse`
- **Error**: `ApiException<ListLargeTradeCounterpartyExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLargeTradeCounterpartyExecutionsRequest` | `src/XinsiderCom0/Requests/LargeTrades/ListLargeTradeCounterpartyExecutionsRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1LargeTradesCounterpartiesExecutionsResponse` | `src/XinsiderCom0/Models/ApiV1LargeTradesCounterpartiesExecutionsResponse.cs` |
| `ListLargeTradeCounterpartyExecutionsError` | `src/XinsiderCom0/Errors/ListLargeTradeCounterpartyExecutionsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListLargeTradeCounterpartyMakers

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListLargeTradeCounterpartyMakers(ListLargeTradeCounterpartyMakersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ExecutionId`, `SnapshotId`
- **Query params (wire ← C#)**: `snapshot_id` ← `SnapshotId`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiV1LargeTradesCounterpartiesExecutionsMakersResponse`
- **Error**: `ApiException<ListLargeTradeCounterpartyMakersError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLargeTradeCounterpartyMakersRequest` | `src/XinsiderCom0/Requests/LargeTrades/ListLargeTradeCounterpartyMakersRequest.cs` |
| `ApiV1LargeTradesCounterpartiesExecutionsMakersResponse` | `src/XinsiderCom0/Models/ApiV1LargeTradesCounterpartiesExecutionsMakersResponse.cs` |
| `ListLargeTradeCounterpartyMakersError` | `src/XinsiderCom0/Errors/ListLargeTradeCounterpartyMakersError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListLargeTradeHistory

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListLargeTradeHistory(ListLargeTradeHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `min_size` ← `MinSize`, `condition_id` ← `ConditionId`, `trader` ← `Trader`, `category` ← `Category`, `min_grade` ← `MinGrade`, `suspicious_only` ← `SuspiciousOnly`, `platform` ← `Platform`, `from` ← `From`, `to` ← `To`, `min_market_volume_share` ← `MinMarketVolumeShare`, `sort` ← `Sort`
- **Returns**: `ApiV1LargeTradesHistoryResponse`
- **Error**: `ApiException<ListLargeTradeHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLargeTradeHistoryRequest` | `src/XinsiderCom0/Requests/LargeTrades/ListLargeTradeHistoryRequest.cs` |
| `MinGrade` | `src/XinsiderCom0/Models/Enums/MinGrade.cs` |
| `Platform` | `src/XinsiderCom0/Models/Enums/Platform.cs` |
| `Sort0XinsiderComLargeTradesApi` | `src/XinsiderCom0/Models/Enums/Sort0XinsiderComLargeTradesApi.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1LargeTradesHistoryResponse` | `src/XinsiderCom0/Models/ApiV1LargeTradesHistoryResponse.cs` |
| `ListLargeTradeHistoryError` | `src/XinsiderCom0/Errors/ListLargeTradeHistoryError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListLargeTrades

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListLargeTrades(ListLargeTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `min_size` ← `MinSize`, `category` ← `Category`, `min_grade` ← `MinGrade`, `suspicious_only` ← `SuspiciousOnly`, `min_market_volume_share` ← `MinMarketVolumeShare`, `sort` ← `Sort`, `since` ← `Since`
- **Returns**: `ApiV1LargeTradesResponse`
- **Error**: `ApiException<ListLargeTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLargeTradesRequest` | `src/XinsiderCom0/Requests/LargeTrades/ListLargeTradesRequest.cs` |
| `MinGrade` | `src/XinsiderCom0/Models/Enums/MinGrade.cs` |
| `Sort0XinsiderComLargeTradesApi` | `src/XinsiderCom0/Models/Enums/Sort0XinsiderComLargeTradesApi.cs` |
| `ApiV1LargeTradesResponse` | `src/XinsiderCom0/Models/ApiV1LargeTradesResponse.cs` |
| `ListLargeTradesError` | `src/XinsiderCom0/Errors/ListLargeTradesError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListWhaleTradeCounterpartyExecutions

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWhaleTradeCounterpartyExecutions(ListWhaleTradeCounterpartyExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `SnapshotId`
- **Query params (wire ← C#)**: `snapshot_id` ← `SnapshotId`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiV1WhaleTradesCounterpartiesExecutionsResponse`
- **Error**: `ApiException<ListWhaleTradeCounterpartyExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWhaleTradeCounterpartyExecutionsRequest` | `src/XinsiderCom0/Requests/LargeTrades/ListWhaleTradeCounterpartyExecutionsRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WhaleTradesCounterpartiesExecutionsResponse` | `src/XinsiderCom0/Models/ApiV1WhaleTradesCounterpartiesExecutionsResponse.cs` |
| `ListWhaleTradeCounterpartyExecutionsError` | `src/XinsiderCom0/Errors/ListWhaleTradeCounterpartyExecutionsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListWhaleTradeCounterpartyMakers

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWhaleTradeCounterpartyMakers(ListWhaleTradeCounterpartyMakersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ExecutionId`, `SnapshotId`
- **Query params (wire ← C#)**: `snapshot_id` ← `SnapshotId`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse`
- **Error**: `ApiException<ListWhaleTradeCounterpartyMakersError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWhaleTradeCounterpartyMakersRequest` | `src/XinsiderCom0/Requests/LargeTrades/ListWhaleTradeCounterpartyMakersRequest.cs` |
| `ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse` | `src/XinsiderCom0/Models/ApiV1WhaleTradesCounterpartiesExecutionsMakersResponse.cs` |
| `ListWhaleTradeCounterpartyMakersError` | `src/XinsiderCom0/Errors/ListWhaleTradeCounterpartyMakersError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListWhaleTradeHistory

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWhaleTradeHistory(ListWhaleTradeHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `min_size` ← `MinSize`, `condition_id` ← `ConditionId`, `trader` ← `Trader`, `category` ← `Category`, `min_grade` ← `MinGrade`, `suspicious_only` ← `SuspiciousOnly`, `platform` ← `Platform`, `from` ← `From`, `to` ← `To`, `min_market_volume_share` ← `MinMarketVolumeShare`, `sort` ← `Sort`
- **Returns**: `ApiV1WhaleTradesHistoryResponse`
- **Error**: `ApiException<ListWhaleTradeHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWhaleTradeHistoryRequest` | `src/XinsiderCom0/Requests/LargeTrades/ListWhaleTradeHistoryRequest.cs` |
| `MinGrade` | `src/XinsiderCom0/Models/Enums/MinGrade.cs` |
| `Platform` | `src/XinsiderCom0/Models/Enums/Platform.cs` |
| `Sort0XinsiderComLargeTradesApi` | `src/XinsiderCom0/Models/Enums/Sort0XinsiderComLargeTradesApi.cs` |
| `ApiV1WhaleTradesHistoryResponse` | `src/XinsiderCom0/Models/ApiV1WhaleTradesHistoryResponse.cs` |
| `ListWhaleTradeHistoryError` | `src/XinsiderCom0/Errors/ListWhaleTradeHistoryError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListWhaleTrades

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWhaleTrades(ListWhaleTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `min_size` ← `MinSize`, `category` ← `Category`, `min_grade` ← `MinGrade`, `suspicious_only` ← `SuspiciousOnly`, `min_market_volume_share` ← `MinMarketVolumeShare`, `sort` ← `Sort`, `since` ← `Since`
- **Returns**: `ApiV1WhaleTradesResponse`
- **Error**: `ApiException<ListWhaleTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWhaleTradesRequest` | `src/XinsiderCom0/Requests/LargeTrades/ListWhaleTradesRequest.cs` |
| `MinGrade` | `src/XinsiderCom0/Models/Enums/MinGrade.cs` |
| `Sort0XinsiderComLargeTradesApi` | `src/XinsiderCom0/Models/Enums/Sort0XinsiderComLargeTradesApi.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WhaleTradesResponse` | `src/XinsiderCom0/Models/ApiV1WhaleTradesResponse.cs` |
| `ListWhaleTradesError` | `src/XinsiderCom0/Errors/ListWhaleTradesError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

