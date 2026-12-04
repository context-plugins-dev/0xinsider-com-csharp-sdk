<!-- Generated file — do not edit; regenerated with the SDK. -->

# Mcp — operations

Accessor: `client.Mcp` · Source: `src/XinsiderCom0/Api/Mcp.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMcpJsonRpcResponse

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateMcpJsonRpcResponse(CreateMcpJsonRpcResponseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV1McpResponse`
- **Error**: `ApiException<CreateMcpJsonRpcResponseError>` — **Case A (typed)**
- **Error accessors**: `TryGetMcpJsonRpcError([NotNullWhen(true)] out McpJsonRpcError? value)` [400] · `TryGetApiError0XinsiderComMcpApi([NotNullWhen(true)] out ApiError0XinsiderComMcpApi? value)` [401, 402, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMcpJsonRpcResponseRequest` | `src/XinsiderCom0/Requests/Mcp/CreateMcpJsonRpcResponseRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `McpProtocolVersion` | `src/XinsiderCom0/Models/Enums/McpProtocolVersion.cs` |
| `ApiV1McpRequest` | `src/XinsiderCom0/Models/ApiV1McpRequest.cs` |
| `ApiV1McpResponse` | `src/XinsiderCom0/Models/ApiV1McpResponse.cs` |
| `CreateMcpJsonRpcResponseError` | `src/XinsiderCom0/Errors/CreateMcpJsonRpcResponseError.cs` |
| `McpJsonRpcError` | `src/XinsiderCom0/Models/McpJsonRpcError.cs` |
| `ApiError0XinsiderComMcpApi` | `src/XinsiderCom0/Models/ApiError0XinsiderComMcpApi.cs` |

### OpenMcpEventStream

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `OpenMcpEventStream(OpenMcpEventStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<OpenMcpEventStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiError0XinsiderComMcpApi([NotNullWhen(true)] out ApiError0XinsiderComMcpApi? value)` [401, 403, 429, 500] · `TryGetMcpJsonRpcError([NotNullWhen(true)] out McpJsonRpcError? value)` [405] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpenMcpEventStreamRequest` | `src/XinsiderCom0/Requests/Mcp/OpenMcpEventStreamRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `McpProtocolVersion` | `src/XinsiderCom0/Models/Enums/McpProtocolVersion.cs` |
| `OpenMcpEventStreamError` | `src/XinsiderCom0/Errors/OpenMcpEventStreamError.cs` |
| `ApiError0XinsiderComMcpApi` | `src/XinsiderCom0/Models/ApiError0XinsiderComMcpApi.cs` |
| `McpJsonRpcError` | `src/XinsiderCom0/Models/McpJsonRpcError.cs` |

