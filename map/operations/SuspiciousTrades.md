<!-- Generated file — do not edit; regenerated with the SDK. -->

# SuspiciousTrades — operations

Accessor: `client.SuspiciousTrades` · Source: `src/XinsiderCom0/Api/SuspiciousTrades.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSuspiciousTrade

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetSuspiciousTrade(GetSuspiciousTradeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1SuspiciousTradesResponseGetSuspiciousTrade`
- **Error**: `ApiException<GetSuspiciousTradeError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSuspiciousTradeRequest` | `src/XinsiderCom0/Requests/SuspiciousTrades/GetSuspiciousTradeRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1SuspiciousTradesResponseGetSuspiciousTrade` | `src/XinsiderCom0/Models/ApiV1SuspiciousTradesResponseGetSuspiciousTrade.cs` |
| `GetSuspiciousTradeError` | `src/XinsiderCom0/Errors/GetSuspiciousTradeError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListSuspiciousTrades

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListSuspiciousTrades(ListSuspiciousTradesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `min_suspicion` ← `MinSuspicion`, `severity` ← `Severity`, `mode` ← `Mode`
- **Returns**: `ApiV1SuspiciousTradesResponse`
- **Error**: `ApiException<ListSuspiciousTradesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSuspiciousTradesRequest` | `src/XinsiderCom0/Requests/SuspiciousTrades/ListSuspiciousTradesRequest.cs` |
| `Severity` | `src/XinsiderCom0/Models/Enums/Severity.cs` |
| `Mode` | `src/XinsiderCom0/Models/Enums/Mode.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1SuspiciousTradesResponse` | `src/XinsiderCom0/Models/ApiV1SuspiciousTradesResponse.cs` |
| `ListSuspiciousTradesError` | `src/XinsiderCom0/Errors/ListSuspiciousTradesError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

