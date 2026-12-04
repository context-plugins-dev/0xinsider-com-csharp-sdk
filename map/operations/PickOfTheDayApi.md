<!-- Generated file — do not edit; regenerated with the SDK. -->

# PickOfTheDayApi — operations

Accessor: `client.PickOfTheDayApi` · Source: `src/XinsiderCom0/Api/PickOfTheDayApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPickOfTheDay

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetPickOfTheDay(GetPickOfTheDayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1PickOfTheDayResponse`
- **Error**: `ApiException<GetPickOfTheDayError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPickOfTheDayRequest` | `src/XinsiderCom0/Requests/PickOfTheDayApi/GetPickOfTheDayRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1PickOfTheDayResponse` | `src/XinsiderCom0/Models/ApiV1PickOfTheDayResponse.cs` |
| `GetPickOfTheDayError` | `src/XinsiderCom0/Errors/GetPickOfTheDayError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetPickOfTheDayArchive

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetPickOfTheDayArchive(GetPickOfTheDayArchiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1PickOfTheDayArchiveResponse`
- **Error**: `ApiException<GetPickOfTheDayArchiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPickOfTheDayArchiveRequest` | `src/XinsiderCom0/Requests/PickOfTheDayApi/GetPickOfTheDayArchiveRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1PickOfTheDayArchiveResponse` | `src/XinsiderCom0/Models/ApiV1PickOfTheDayArchiveResponse.cs` |
| `GetPickOfTheDayArchiveError` | `src/XinsiderCom0/Errors/GetPickOfTheDayArchiveError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetPickOfTheDayLedger

- **Signature**: `GetPickOfTheDayLedger(GetPickOfTheDayLedgerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1PickOfTheDayLedgerResponse`
- **Error**: `ApiException<GetPickOfTheDayLedgerError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [408, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPickOfTheDayLedgerRequest` | `src/XinsiderCom0/Requests/PickOfTheDayApi/GetPickOfTheDayLedgerRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1PickOfTheDayLedgerResponse` | `src/XinsiderCom0/Models/ApiV1PickOfTheDayLedgerResponse.cs` |
| `GetPickOfTheDayLedgerError` | `src/XinsiderCom0/Errors/GetPickOfTheDayLedgerError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetPickOfTheDayLedgerEntry

- **Signature**: `GetPickOfTheDayLedgerEntry(GetPickOfTheDayLedgerEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PickId`
- **Returns**: `ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry`
- **Error**: `ApiException<GetPickOfTheDayLedgerEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 404, 408, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPickOfTheDayLedgerEntryRequest` | `src/XinsiderCom0/Requests/PickOfTheDayApi/GetPickOfTheDayLedgerEntryRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry` | `src/XinsiderCom0/Models/ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry.cs` |
| `GetPickOfTheDayLedgerEntryError` | `src/XinsiderCom0/Errors/GetPickOfTheDayLedgerEntryError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

