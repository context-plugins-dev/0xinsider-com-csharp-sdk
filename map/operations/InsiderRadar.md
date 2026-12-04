<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsiderRadar — operations

Accessor: `client.InsiderRadar` · Source: `src/XinsiderCom0/Api/InsiderRadar.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetInsiderRadarFlag

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetInsiderRadarFlag(GetInsiderRadarFlagRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1InsiderRadarResponseGetInsiderRadarFlag`
- **Error**: `ApiException<GetInsiderRadarFlagError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInsiderRadarFlagRequest` | `src/XinsiderCom0/Requests/InsiderRadar/GetInsiderRadarFlagRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1InsiderRadarResponseGetInsiderRadarFlag` | `src/XinsiderCom0/Models/ApiV1InsiderRadarResponseGetInsiderRadarFlag.cs` |
| `GetInsiderRadarFlagError` | `src/XinsiderCom0/Errors/GetInsiderRadarFlagError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListInsiderRadar

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListInsiderRadar(ListInsiderRadarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `min_suspicion` ← `MinSuspicion`, `severity` ← `Severity`, `mode` ← `Mode`
- **Returns**: `ApiV1InsiderRadarResponse`
- **Error**: `ApiException<ListInsiderRadarError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInsiderRadarRequest` | `src/XinsiderCom0/Requests/InsiderRadar/ListInsiderRadarRequest.cs` |
| `Severity` | `src/XinsiderCom0/Models/Enums/Severity.cs` |
| `Mode` | `src/XinsiderCom0/Models/Enums/Mode.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1InsiderRadarResponse` | `src/XinsiderCom0/Models/ApiV1InsiderRadarResponse.cs` |
| `ListInsiderRadarError` | `src/XinsiderCom0/Errors/ListInsiderRadarError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

