<!-- Generated file — do not edit; regenerated with the SDK. -->

# Onboarding — operations

Accessor: `client.Onboarding` · Source: `src/XinsiderCom0/Api/Onboarding.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RegisterAgent

- **Signature**: `RegisterAgent(RegisterAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1AgentsRegisterResponse`
- **Error**: `ApiException<RegisterAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [408, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterAgentRequest` | `src/XinsiderCom0/Requests/Onboarding/RegisterAgentRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1AgentsRegisterResponse` | `src/XinsiderCom0/Models/ApiV1AgentsRegisterResponse.cs` |
| `RegisterAgentError` | `src/XinsiderCom0/Errors/RegisterAgentError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

