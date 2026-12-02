<!-- Generated file — do not edit; regenerated with the SDK. -->

# Traders — operations

Accessor: `client.Traders` · Source: `src/XinsiderCom0/Api/Traders.cs` · 18 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetTraders

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `BatchGetTraders(BatchGetTradersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV1TradersBatchResponse`
- **Error**: `ApiException<BatchGetTradersError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 413, 415, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetTradersRequest` | `src/XinsiderCom0/Requests/Traders/BatchGetTradersRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TradersBatchRequest` | `src/XinsiderCom0/Models/ApiV1TradersBatchRequest.cs` |
| `ApiV1TradersBatchResponse` | `src/XinsiderCom0/Models/ApiV1TradersBatchResponse.cs` |
| `BatchGetTradersError` | `src/XinsiderCom0/Errors/BatchGetTradersError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### CancelTraderExport

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CancelTraderExport(CancelTraderExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`, `JobId`
- **Query params (wire ← C#)**: `job_id` ← `JobId`
- **Returns**: `TraderExportJob`
- **Error**: `ApiException<CancelTraderExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelTraderExportRequest` | `src/XinsiderCom0/Requests/Traders/CancelTraderExportRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `TraderExportJob` | `src/XinsiderCom0/Models/TraderExportJob.cs` |
| `CancelTraderExportError` | `src/XinsiderCom0/Errors/CancelTraderExportError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### CancelWhaleDataset

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CancelWhaleDataset(CancelWhaleDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `WhaleDatasetJob`
- **Error**: `ApiException<CancelWhaleDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelWhaleDatasetRequest` | `src/XinsiderCom0/Requests/Traders/CancelWhaleDatasetRequest.cs` |
| `WhaleDatasetJob` | `src/XinsiderCom0/Models/WhaleDatasetJob.cs` |
| `CancelWhaleDatasetError` | `src/XinsiderCom0/Errors/CancelWhaleDatasetError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### DownloadTraderExport

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DownloadTraderExport(DownloadTraderExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`, `JobId`
- **Query params (wire ← C#)**: `job_id` ← `JobId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DownloadTraderExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 410, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DownloadTraderExportRequest` | `src/XinsiderCom0/Requests/Traders/DownloadTraderExportRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `DownloadTraderExportError` | `src/XinsiderCom0/Errors/DownloadTraderExportError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### DownloadWhaleDataset

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DownloadWhaleDataset(DownloadWhaleDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DownloadWhaleDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 410, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DownloadWhaleDatasetRequest` | `src/XinsiderCom0/Requests/Traders/DownloadWhaleDatasetRequest.cs` |
| `DownloadWhaleDatasetError` | `src/XinsiderCom0/Errors/DownloadWhaleDatasetError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetPositionTimeline

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetPositionTimeline(GetPositionTimelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`, `ConditionId`
- **Query params (wire ← C#)**: `condition_id` ← `ConditionId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiV1TraderPositionTimelineResponse`
- **Error**: `ApiException<GetPositionTimelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPositionTimelineRequest` | `src/XinsiderCom0/Requests/Traders/GetPositionTimelineRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TraderPositionTimelineResponse` | `src/XinsiderCom0/Models/ApiV1TraderPositionTimelineResponse.cs` |
| `GetPositionTimelineError` | `src/XinsiderCom0/Errors/GetPositionTimelineError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetPositionTimelineById

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetPositionTimelineById(GetPositionTimelineByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Trader`, `ConditionId`
- **Query params (wire ← C#)**: `condition_id` ← `ConditionId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiV1TradersPositionTimelineResponse`
- **Error**: `ApiException<GetPositionTimelineByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPositionTimelineByIdRequest` | `src/XinsiderCom0/Requests/Traders/GetPositionTimelineByIdRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TradersPositionTimelineResponse` | `src/XinsiderCom0/Models/ApiV1TradersPositionTimelineResponse.cs` |
| `GetPositionTimelineByIdError` | `src/XinsiderCom0/Errors/GetPositionTimelineByIdError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetTrader

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTrader(GetTraderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `expand` ← `ExpandQuery`, `max_age_s` ← `MaxAgeS`
- **Returns**: `ApiV1TraderResponse`
- **Error**: `ApiException<GetTraderError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 409, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTraderRequest` | `src/XinsiderCom0/Requests/Traders/GetTraderRequest.cs` |
| `Expand0XinsiderComTradersApi` | `src/XinsiderCom0/Models/Enums/Expand0XinsiderComTradersApi.cs` |
| `Expand10XinsiderComTradersApi` | `src/XinsiderCom0/Models/Enums/Expand10XinsiderComTradersApi.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TraderResponse` | `src/XinsiderCom0/Models/ApiV1TraderResponse.cs` |
| `GetTraderError` | `src/XinsiderCom0/Errors/GetTraderError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetTraderCategoryRecords

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTraderCategoryRecords(GetTraderCategoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `category` ← `Category`
- **Returns**: `ApiV1TraderCategoriesResponse`
- **Error**: `ApiException<GetTraderCategoryRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTraderCategoryRecordsRequest` | `src/XinsiderCom0/Requests/Traders/GetTraderCategoryRecordsRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TraderCategoriesResponse` | `src/XinsiderCom0/Models/ApiV1TraderCategoriesResponse.cs` |
| `GetTraderCategoryRecordsError` | `src/XinsiderCom0/Errors/GetTraderCategoryRecordsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetTraderContext

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTraderContext(GetTraderContextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Returns**: `ApiV1TraderContextResponse`
- **Error**: `ApiException<GetTraderContextError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTraderContextRequest` | `src/XinsiderCom0/Requests/Traders/GetTraderContextRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TraderContextResponse` | `src/XinsiderCom0/Models/ApiV1TraderContextResponse.cs` |
| `GetTraderContextError` | `src/XinsiderCom0/Errors/GetTraderContextError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetTraderContextMarkdown

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTraderContextMarkdown(GetTraderContextMarkdownRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Returns**: `string`
- **Error**: `ApiException<GetTraderContextMarkdownError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTraderContextMarkdownRequest` | `src/XinsiderCom0/Requests/Traders/GetTraderContextMarkdownRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `GetTraderContextMarkdownError` | `src/XinsiderCom0/Errors/GetTraderContextMarkdownError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetTraderExportSnapshot

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTraderExportSnapshot(GetTraderExportSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Returns**: `ApiV1TraderExportResponse`
- **Error**: `ApiException<GetTraderExportSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTraderExportSnapshotRequest` | `src/XinsiderCom0/Requests/Traders/GetTraderExportSnapshotRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TraderExportResponse` | `src/XinsiderCom0/Models/ApiV1TraderExportResponse.cs` |
| `GetTraderExportSnapshotError` | `src/XinsiderCom0/Errors/GetTraderExportSnapshotError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetTraderExportStatus

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTraderExportStatus(GetTraderExportStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`, `JobId`
- **Query params (wire ← C#)**: `job_id` ← `JobId`
- **Returns**: `TraderExportJob`
- **Error**: `ApiException<GetTraderExportStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTraderExportStatusRequest` | `src/XinsiderCom0/Requests/Traders/GetTraderExportStatusRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `TraderExportJob` | `src/XinsiderCom0/Models/TraderExportJob.cs` |
| `GetTraderExportStatusError` | `src/XinsiderCom0/Errors/GetTraderExportStatusError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetTraderGradeAt

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTraderGradeAt(GetTraderGradeAtRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`, `AsOf`
- **Query params (wire ← C#)**: `as_of` ← `AsOf`
- **Returns**: `ApiV1TraderGradeAtResponse`
- **Error**: `ApiException<GetTraderGradeAtError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTraderGradeAtRequest` | `src/XinsiderCom0/Requests/Traders/GetTraderGradeAtRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TraderGradeAtResponse` | `src/XinsiderCom0/Models/ApiV1TraderGradeAtResponse.cs` |
| `GetTraderGradeAtError` | `src/XinsiderCom0/Errors/GetTraderGradeAtError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetTraderPnl

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTraderPnl(GetTraderPnlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `sections` ← `Sections`, `sections[]` ← `SectionsQuery`
- **Returns**: `ApiV1TraderPnlResponse`
- **Error**: `ApiException<GetTraderPnlError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTraderPnlRequest` | `src/XinsiderCom0/Requests/Traders/GetTraderPnlRequest.cs` |
| `Section` | `src/XinsiderCom0/Models/Enums/Section.cs` |
| `Sections` | `src/XinsiderCom0/Models/Enums/Sections.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1TraderPnlResponse` | `src/XinsiderCom0/Models/ApiV1TraderPnlResponse.cs` |
| `GetTraderPnlError` | `src/XinsiderCom0/Errors/GetTraderPnlError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetWhaleDatasetStatus

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetWhaleDatasetStatus(GetWhaleDatasetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `WhaleDatasetJob`
- **Error**: `ApiException<GetWhaleDatasetStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWhaleDatasetStatusRequest` | `src/XinsiderCom0/Requests/Traders/GetWhaleDatasetStatusRequest.cs` |
| `WhaleDatasetJob` | `src/XinsiderCom0/Models/WhaleDatasetJob.cs` |
| `GetWhaleDatasetStatusError` | `src/XinsiderCom0/Errors/GetWhaleDatasetStatusError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### SubmitTraderExport

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `SubmitTraderExport(SubmitTraderExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Address`
- **Query params (wire ← C#)**: `format` ← `Format`, `fresh` ← `Fresh`
- **Returns**: `TraderExportJob`
- **Error**: `ApiException<SubmitTraderExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitTraderExportRequest` | `src/XinsiderCom0/Requests/Traders/SubmitTraderExportRequest.cs` |
| `Format` | `src/XinsiderCom0/Models/Enums/Format.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `TraderExportJob` | `src/XinsiderCom0/Models/TraderExportJob.cs` |
| `SubmitTraderExportError` | `src/XinsiderCom0/Errors/SubmitTraderExportError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### SubmitWhaleDataset

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `SubmitWhaleDataset(SubmitWhaleDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `WhaleDatasetJob`
- **Error**: `ApiException<SubmitWhaleDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitWhaleDatasetRequest` | `src/XinsiderCom0/Requests/Traders/SubmitWhaleDatasetRequest.cs` |
| `ApiV1DatasetsWhaleTradesRequest` | `src/XinsiderCom0/Models/ApiV1DatasetsWhaleTradesRequest.cs` |
| `WhaleDatasetJob` | `src/XinsiderCom0/Models/WhaleDatasetJob.cs` |
| `SubmitWhaleDatasetError` | `src/XinsiderCom0/Errors/SubmitWhaleDatasetError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

