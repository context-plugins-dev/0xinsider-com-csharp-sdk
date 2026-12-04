<!-- Generated file — do not edit; regenerated with the SDK. -->

# Games — operations

Accessor: `client.Games` · Source: `src/XinsiderCom0/Api/Games.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetGame

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetGame(GetGameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventSlug`
- **Returns**: `ApiV1GamesResponseGetGame`
- **Error**: `ApiException<GetGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGameRequest` | `src/XinsiderCom0/Requests/Games/GetGameRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1GamesResponseGetGame` | `src/XinsiderCom0/Models/ApiV1GamesResponseGetGame.cs` |
| `GetGameError` | `src/XinsiderCom0/Errors/GetGameError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListGames

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListGames(ListGamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `sport` ← `Sport`, `league` ← `League`, `status` ← `Status`, `starts_after` ← `StartsAfter`, `starts_before` ← `StartsBefore`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ApiV1GamesResponse`
- **Error**: `ApiException<ListGamesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGamesRequest` | `src/XinsiderCom0/Requests/Games/ListGamesRequest.cs` |
| `Status0XinsiderComGamesApi` | `src/XinsiderCom0/Models/Enums/Status0XinsiderComGamesApi.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1GamesResponse` | `src/XinsiderCom0/Models/ApiV1GamesResponse.cs` |
| `ListGamesError` | `src/XinsiderCom0/Errors/ListGamesError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

