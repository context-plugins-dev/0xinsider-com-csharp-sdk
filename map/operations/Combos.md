<!-- Generated file — do not edit; regenerated with the SDK. -->

# Combos — operations

Accessor: `client.Combos` · Source: `src/XinsiderCom0/Api/Combos.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCombo

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetCombo(GetComboRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConditionId`
- **Returns**: `ComboResponse`
- **Error**: `ApiException<GetComboError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetComboRequest` | `src/XinsiderCom0/Requests/Combos/GetComboRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ComboResponse` | `src/XinsiderCom0/Models/ComboResponse.cs` |
| `GetComboError` | `src/XinsiderCom0/Errors/GetComboError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetCombosSummary

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetCombosSummary(GetCombosSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CombosSummaryResponse`
- **Error**: `ApiException<GetCombosSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCombosSummaryRequest` | `src/XinsiderCom0/Requests/Combos/GetCombosSummaryRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `CombosSummaryResponse` | `src/XinsiderCom0/Models/CombosSummaryResponse.cs` |
| `GetCombosSummaryError` | `src/XinsiderCom0/Errors/GetCombosSummaryError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListComboFills

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListComboFills(ListComboFillsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `result` ← `Result`, `legs` ← `Legs`, `min_stake` ← `MinStake`, `min_multiplier` ← `MinMultiplier`, `grades` ← `Grades`, `sports` ← `Sports`, `sort` ← `Sort`, `window` ← `Window`, `limit` ← `Limit`, `cursor` ← `Cursor`, `offset` ← `Offset`
- **Returns**: `ComboFillsResponse`
- **Error**: `ApiException<ListComboFillsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComboFillsRequest` | `src/XinsiderCom0/Requests/Combos/ListComboFillsRequest.cs` |
| `Sort` | `src/XinsiderCom0/Models/Enums/Sort.cs` |
| `Window` | `src/XinsiderCom0/Models/Enums/Window.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ComboFillsResponse` | `src/XinsiderCom0/Models/ComboFillsResponse.cs` |
| `ListComboFillsError` | `src/XinsiderCom0/Errors/ListComboFillsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

