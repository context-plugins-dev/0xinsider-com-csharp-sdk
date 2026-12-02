<!-- Generated file — do not edit; regenerated with the SDK. -->

# LargePositions — operations

Accessor: `client.LargePositions` · Source: `src/XinsiderCom0/Api/LargePositions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListLargePositions

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListLargePositions(ListLargePositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `min_size` ← `MinSize`, `category` ← `Category`, `min_grade` ← `MinGrade`, `condition_id` ← `ConditionId`
- **Returns**: `ApiV1LargePositionsResponse`
- **Error**: `ApiException<ListLargePositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLargePositionsRequest` | `src/XinsiderCom0/Requests/LargePositions/ListLargePositionsRequest.cs` |
| `MinGrade` | `src/XinsiderCom0/Models/Enums/MinGrade.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1LargePositionsResponse` | `src/XinsiderCom0/Models/ApiV1LargePositionsResponse.cs` |
| `ListLargePositionsError` | `src/XinsiderCom0/Errors/ListLargePositionsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

