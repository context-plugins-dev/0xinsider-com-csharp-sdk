<!-- Generated file — do not edit; regenerated with the SDK. -->

# Account — operations

Accessor: `client.Account` · Source: `src/XinsiderCom0/Api/Account.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAccountIdentity

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetAccountIdentity(GetAccountIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccountIdentity`
- **Error**: `ApiException<GetAccountIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [401, 403, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountIdentityRequest` | `src/XinsiderCom0/Requests/Account/GetAccountIdentityRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `AccountIdentity` | `src/XinsiderCom0/Models/AccountIdentity.cs` |
| `GetAccountIdentityError` | `src/XinsiderCom0/Errors/GetAccountIdentityError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

