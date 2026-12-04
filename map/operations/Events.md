<!-- Generated file — do not edit; regenerated with the SDK. -->

# Events — operations

Accessor: `client.Events` · Source: `src/XinsiderCom0/Api/Events.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEventReplaySince

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetEventReplaySince(GetEventReplaySinceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`, `trader` ← `Trader`, `condition_id` ← `ConditionId`, `min_grade` ← `MinGrade`, `min_size` ← `MinSize`, `expand[]` ← `Expand`, `expand` ← `ExpandQuery`
- **Returns**: `ApiV1EventsFeedSinceResponse`
- **Error**: `ApiException<GetEventReplaySinceError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventReplaySinceRequest` | `src/XinsiderCom0/Requests/Events/GetEventReplaySinceRequest.cs` |
| `MinGradeGetEventReplaySince` | `src/XinsiderCom0/Models/Enums/MinGradeGetEventReplaySince.cs` |
| `MinSize` | `src/XinsiderCom0/Models/AnyOf/MinSize.cs` |
| `ExpandGetEventReplaySince` | `src/XinsiderCom0/Models/Enums/ExpandGetEventReplaySince.cs` |
| `Expand` | `src/XinsiderCom0/Models/Enums/Expand.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1EventsFeedSinceResponse` | `src/XinsiderCom0/Models/ApiV1EventsFeedSinceResponse.cs` |
| `GetEventReplaySinceError` | `src/XinsiderCom0/Errors/GetEventReplaySinceError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

