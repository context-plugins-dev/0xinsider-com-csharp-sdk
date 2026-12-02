<!-- Generated file — do not edit; regenerated with the SDK. -->

# SystemApi — operations

Accessor: `client.SystemApi` · Source: `src/XinsiderCom0/Api/SystemApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApiDiscovery

- **Signature**: `GetApiDiscovery(GetApiDiscoveryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1Response`
- **Error**: `ApiException<GetApiDiscoveryError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [408, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApiDiscoveryRequest` | `src/XinsiderCom0/Requests/SystemApi/GetApiDiscoveryRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1Response` | `src/XinsiderCom0/Models/ApiV1Response.cs` |
| `GetApiDiscoveryError` | `src/XinsiderCom0/Errors/GetApiDiscoveryError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetCoverage

- **Signature**: `GetCoverage(GetCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1CoverageResponse`
- **Error**: `ApiException<GetCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [408, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCoverageRequest` | `src/XinsiderCom0/Requests/SystemApi/GetCoverageRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1CoverageResponse` | `src/XinsiderCom0/Models/ApiV1CoverageResponse.cs` |
| `GetCoverageError` | `src/XinsiderCom0/Errors/GetCoverageError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetHealth

- **Signature**: `GetHealth(GetHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1HealthResponse`
- **Error**: `ApiException<GetHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [408, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHealthRequest` | `src/XinsiderCom0/Requests/SystemApi/GetHealthRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1HealthResponse` | `src/XinsiderCom0/Models/ApiV1HealthResponse.cs` |
| `GetHealthError` | `src/XinsiderCom0/Errors/GetHealthError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetPlatforms

- **Signature**: `GetPlatforms(GetPlatformsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1PlatformsResponse`
- **Error**: `ApiException<GetPlatformsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [408, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPlatformsRequest` | `src/XinsiderCom0/Requests/SystemApi/GetPlatformsRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1PlatformsResponse` | `src/XinsiderCom0/Models/ApiV1PlatformsResponse.cs` |
| `GetPlatformsError` | `src/XinsiderCom0/Errors/GetPlatformsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### RedirectApiOpenapiSpec

- **Signature**: `RedirectApiOpenapiSpec(RedirectApiOpenapiSpecRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RedirectApiOpenapiSpecError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [408, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RedirectApiOpenapiSpecRequest` | `src/XinsiderCom0/Requests/SystemApi/RedirectApiOpenapiSpecRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `RedirectApiOpenapiSpecError` | `src/XinsiderCom0/Errors/RedirectApiOpenapiSpecError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

