<!-- Generated file — do not edit; regenerated with the SDK. -->

# Leaderboard — operations

Accessor: `client.Leaderboard` · Source: `src/XinsiderCom0/Api/Leaderboard.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListLeaderboard

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListLeaderboard(ListLeaderboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `category` ← `Category`, `strategy` ← `Strategy`
- **Returns**: `ApiV1LeaderboardResponse`
- **Error**: `ApiException<ListLeaderboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLeaderboardRequest` | `src/XinsiderCom0/Requests/Leaderboard/ListLeaderboardRequest.cs` |
| `Strategy` | `src/XinsiderCom0/Models/Enums/Strategy.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1LeaderboardResponse` | `src/XinsiderCom0/Models/ApiV1LeaderboardResponse.cs` |
| `ListLeaderboardError` | `src/XinsiderCom0/Errors/ListLeaderboardError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListTrendingWallets

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListTrendingWallets(ListTrendingWalletsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `window` ← `Window`
- **Returns**: `ApiV1LeaderboardTrendingResponse`
- **Error**: `ApiException<ListTrendingWalletsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrendingWalletsRequest` | `src/XinsiderCom0/Requests/Leaderboard/ListTrendingWalletsRequest.cs` |
| `Window0XinsiderComLeaderboardApi` | `src/XinsiderCom0/Models/Enums/Window0XinsiderComLeaderboardApi.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1LeaderboardTrendingResponse` | `src/XinsiderCom0/Models/ApiV1LeaderboardTrendingResponse.cs` |
| `ListTrendingWalletsError` | `src/XinsiderCom0/Errors/ListTrendingWalletsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

