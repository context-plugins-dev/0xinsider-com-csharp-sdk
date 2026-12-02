<!-- Generated file — do not edit; regenerated with the SDK. -->

# Streaming — operations

Accessor: `client.Streaming` · Source: `src/XinsiderCom0/Api/Streaming.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetStream

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetStream(GetStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `last_event_id` ← `LastEventIdQuery`, `seq` ← `Seq`, `event` ← `Event`, `condition_id` ← `ConditionId`, `min_grade` ← `MinGrade`, `wallet` ← `Wallet`, `min_size` ← `MinSize`
- **Returns**: `IAsyncEnumerable<string>`
- **Error**: `ApiException<GetStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamRequest` | `src/XinsiderCom0/Requests/Streaming/GetStreamRequest.cs` |
| `MinGrade` | `src/XinsiderCom0/Models/Enums/MinGrade.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `GetStreamError` | `src/XinsiderCom0/Errors/GetStreamError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

