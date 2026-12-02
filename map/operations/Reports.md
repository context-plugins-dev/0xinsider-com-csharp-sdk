<!-- Generated file — do not edit; regenerated with the SDK. -->

# Reports — operations

Accessor: `client.Reports` · Source: `src/XinsiderCom0/Api/Reports.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetDailyReportSnapshot

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetDailyReportSnapshot(GetDailyReportSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Query params (wire ← C#)**: `date` ← `Date`
- **Returns**: `ApiV1ReportsDailyResponse`
- **Error**: `ApiException<GetDailyReportSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDailyReportSnapshotRequest` | `src/XinsiderCom0/Requests/Reports/GetDailyReportSnapshotRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1ReportsDailyResponse` | `src/XinsiderCom0/Models/ApiV1ReportsDailyResponse.cs` |
| `GetDailyReportSnapshotError` | `src/XinsiderCom0/Errors/GetDailyReportSnapshotError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetMonthlyReportSnapshot

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetMonthlyReportSnapshot(GetMonthlyReportSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Month`
- **Query params (wire ← C#)**: `month` ← `Month`
- **Returns**: `ApiV1ReportsMonthlyResponse`
- **Error**: `ApiException<GetMonthlyReportSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMonthlyReportSnapshotRequest` | `src/XinsiderCom0/Requests/Reports/GetMonthlyReportSnapshotRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1ReportsMonthlyResponse` | `src/XinsiderCom0/Models/ApiV1ReportsMonthlyResponse.cs` |
| `GetMonthlyReportSnapshotError` | `src/XinsiderCom0/Errors/GetMonthlyReportSnapshotError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetReports

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetReports(GetReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Granularity`, `Period`
- **Query params (wire ← C#)**: `granularity` ← `Granularity`, `period` ← `Period`
- **Returns**: `ApiV1ReportsResponse`
- **Error**: `ApiException<GetReportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReportsRequest` | `src/XinsiderCom0/Requests/Reports/GetReportsRequest.cs` |
| `Granularity` | `src/XinsiderCom0/Models/Enums/Granularity.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1ReportsResponse` | `src/XinsiderCom0/Models/ApiV1ReportsResponse.cs` |
| `GetReportsError` | `src/XinsiderCom0/Errors/GetReportsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetWeeklyReportSnapshot

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetWeeklyReportSnapshot(GetWeeklyReportSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `week` ← `Week`
- **Returns**: `ApiV1ReportsWeeklyResponse`
- **Error**: `ApiException<GetWeeklyReportSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWeeklyReportSnapshotRequest` | `src/XinsiderCom0/Requests/Reports/GetWeeklyReportSnapshotRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1ReportsWeeklyResponse` | `src/XinsiderCom0/Models/ApiV1ReportsWeeklyResponse.cs` |
| `GetWeeklyReportSnapshotError` | `src/XinsiderCom0/Errors/GetWeeklyReportSnapshotError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

