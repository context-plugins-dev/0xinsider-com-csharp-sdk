<!-- Generated file — do not edit; regenerated with the SDK. -->

# Content — operations

Accessor: `client.Content` · Source: `src/XinsiderCom0/Api/Content.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SearchContent

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `SearchContent(SearchContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`
- **Returns**: `ApiV1ContentSearchResponse`
- **Error**: `ApiException<SearchContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchContentRequest` | `src/XinsiderCom0/Requests/Content/SearchContentRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1ContentSearchResponse` | `src/XinsiderCom0/Models/ApiV1ContentSearchResponse.cs` |
| `SearchContentError` | `src/XinsiderCom0/Errors/SearchContentError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

