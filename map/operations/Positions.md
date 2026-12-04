<!-- Generated file — do not edit; regenerated with the SDK. -->

# Positions — operations

Accessor: `client.Positions` · Source: `src/XinsiderCom0/Api/Positions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListPositions

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPositions(ListPositionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `consistency` ← `Consistency`, `min_size` ← `MinSize`, `category` ← `Category`, `condition_id` ← `ConditionId`, `wallet` ← `Wallet`, `wallet[]` ← `WalletQuery`, `min_grade` ← `MinGrade`, `side` ← `Side`
- **Returns**: `ApiV1PositionsResponse`
- **Error**: `ApiException<ListPositionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPositionsRequest` | `src/XinsiderCom0/Requests/Positions/ListPositionsRequest.cs` |
| `Consistency` | `src/XinsiderCom0/Models/Enums/Consistency.cs` |
| `MinGrade` | `src/XinsiderCom0/Models/Enums/MinGrade.cs` |
| `SideListPositions` | `src/XinsiderCom0/Models/Enums/SideListPositions.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1PositionsResponse` | `src/XinsiderCom0/Models/ApiV1PositionsResponse.cs` |
| `ListPositionsError` | `src/XinsiderCom0/Errors/ListPositionsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

