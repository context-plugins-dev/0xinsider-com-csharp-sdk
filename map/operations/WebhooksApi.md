<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksApi — operations

Accessor: `client.WebhooksApi` · Source: `src/XinsiderCom0/Api/WebhooksApi.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateWebhookSecret

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ActivateWebhookSecret(ActivateWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1WebhooksRotateSecretActivateResponse`
- **Error**: `ApiException<ActivateWebhookSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 409, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateWebhookSecretRequest` | `src/XinsiderCom0/Requests/WebhooksApi/ActivateWebhookSecretRequest.cs` |
| `ApiV1WebhooksRotateSecretActivateResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksRotateSecretActivateResponse.cs` |
| `ActivateWebhookSecretError` | `src/XinsiderCom0/Errors/ActivateWebhookSecretError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### CreateWebhook

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateWebhook(CreateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV1WebhooksResponseWithoutHasMore`
- **Error**: `ApiException<CreateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 409, 413, 415, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWebhookOperationRequest` | `src/XinsiderCom0/Requests/WebhooksApi/CreateWebhookOperationRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `CreateWebhookRequest` | `src/XinsiderCom0/Models/CreateWebhookRequest.cs` |
| `ApiV1WebhooksResponseWithoutHasMore` | `src/XinsiderCom0/Models/ApiV1WebhooksResponseWithoutHasMore.cs` |
| `CreateWebhookError` | `src/XinsiderCom0/Errors/CreateWebhookError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### CreateWebhookVerificationAttempt

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateWebhookVerificationAttempt(CreateWebhookVerificationAttemptOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `ApiV1WebhooksVerificationAttemptsResponse`
- **Error**: `ApiException<CreateWebhookVerificationAttemptError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 409, 413, 415, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWebhookVerificationAttemptOperationRequest` | `src/XinsiderCom0/Requests/WebhooksApi/CreateWebhookVerificationAttemptOperationRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `CreateWebhookVerificationAttemptRequest` | `src/XinsiderCom0/Models/CreateWebhookVerificationAttemptRequest.cs` |
| `ApiV1WebhooksVerificationAttemptsResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksVerificationAttemptsResponse.cs` |
| `CreateWebhookVerificationAttemptError` | `src/XinsiderCom0/Errors/CreateWebhookVerificationAttemptError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### DeleteWebhook

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1WebhooksResponseWithoutHasMore`
- **Error**: `ApiException<DeleteWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [401, 402, 403, 404, 408, 409, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebhookRequest` | `src/XinsiderCom0/Requests/WebhooksApi/DeleteWebhookRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WebhooksResponseWithoutHasMore` | `src/XinsiderCom0/Models/ApiV1WebhooksResponseWithoutHasMore.cs` |
| `DeleteWebhookError` | `src/XinsiderCom0/Errors/DeleteWebhookError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetWebhook

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1WebhooksResponseWithoutHasMore`
- **Error**: `ApiException<GetWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebhookRequest` | `src/XinsiderCom0/Requests/WebhooksApi/GetWebhookRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WebhooksResponseWithoutHasMore` | `src/XinsiderCom0/Models/ApiV1WebhooksResponseWithoutHasMore.cs` |
| `GetWebhookError` | `src/XinsiderCom0/Errors/GetWebhookError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### GetWebhookVerificationAttempt

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetWebhookVerificationAttempt(GetWebhookVerificationAttemptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `AttemptId`
- **Returns**: `ApiV1WebhooksVerificationAttemptsResponse`
- **Error**: `ApiException<GetWebhookVerificationAttemptError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 413, 415, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWebhookVerificationAttemptRequest` | `src/XinsiderCom0/Requests/WebhooksApi/GetWebhookVerificationAttemptRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WebhooksVerificationAttemptsResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksVerificationAttemptsResponse.cs` |
| `GetWebhookVerificationAttemptError` | `src/XinsiderCom0/Errors/GetWebhookVerificationAttemptError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListWebhookDeliveries

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWebhookDeliveries(ListWebhookDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `ApiV1WebhooksDeliveriesResponse`
- **Error**: `ApiException<ListWebhookDeliveriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhookDeliveriesRequest` | `src/XinsiderCom0/Requests/WebhooksApi/ListWebhookDeliveriesRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WebhooksDeliveriesResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksDeliveriesResponse.cs` |
| `ListWebhookDeliveriesError` | `src/XinsiderCom0/Errors/ListWebhookDeliveriesError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListWebhookEvents

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWebhookEvents(ListWebhookEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1WebhooksEventsResponse`
- **Error**: `ApiException<ListWebhookEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhookEventsRequest` | `src/XinsiderCom0/Requests/WebhooksApi/ListWebhookEventsRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WebhooksEventsResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksEventsResponse.cs` |
| `ListWebhookEventsError` | `src/XinsiderCom0/Errors/ListWebhookEventsError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### ListWebhooks

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWebhooks(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1WebhooksResponse`
- **Error**: `ApiException<ListWebhooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 408, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhooksRequest` | `src/XinsiderCom0/Requests/WebhooksApi/ListWebhooksRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WebhooksResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksResponse.cs` |
| `ListWebhooksError` | `src/XinsiderCom0/Errors/ListWebhooksError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### PrepareWebhookSecret

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `PrepareWebhookSecret(PrepareWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1WebhooksRotateSecretPrepareResponse`
- **Error**: `ApiException<PrepareWebhookSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 409, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PrepareWebhookSecretRequest` | `src/XinsiderCom0/Requests/WebhooksApi/PrepareWebhookSecretRequest.cs` |
| `ApiV1WebhooksRotateSecretPrepareResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksRotateSecretPrepareResponse.cs` |
| `PrepareWebhookSecretError` | `src/XinsiderCom0/Errors/PrepareWebhookSecretError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### RedeliverWebhookDelivery

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RedeliverWebhookDelivery(RedeliverWebhookDeliveryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `DeliveryId`
- **Returns**: `ApiV1WebhooksDeliveriesRedeliverResponse`
- **Error**: `ApiException<RedeliverWebhookDeliveryError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 409, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RedeliverWebhookDeliveryRequest` | `src/XinsiderCom0/Requests/WebhooksApi/RedeliverWebhookDeliveryRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WebhooksDeliveriesRedeliverResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksDeliveriesRedeliverResponse.cs` |
| `RedeliverWebhookDeliveryError` | `src/XinsiderCom0/Errors/RedeliverWebhookDeliveryError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### RetireWebhookSecret

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RetireWebhookSecret(RetireWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1WebhooksRotateSecretRetireResponse`
- **Error**: `ApiException<RetireWebhookSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 409, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetireWebhookSecretRequest` | `src/XinsiderCom0/Requests/WebhooksApi/RetireWebhookSecretRequest.cs` |
| `ApiV1WebhooksRotateSecretRetireResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksRotateSecretRetireResponse.cs` |
| `RetireWebhookSecretError` | `src/XinsiderCom0/Errors/RetireWebhookSecretError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### RotateWebhookSecret

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RotateWebhookSecret(RotateWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1WebhooksRotateSecretResponse`
- **Error**: `ApiException<RotateWebhookSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 409, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RotateWebhookSecretRequest` | `src/XinsiderCom0/Requests/WebhooksApi/RotateWebhookSecretRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `ApiV1WebhooksRotateSecretResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksRotateSecretResponse.cs` |
| `RotateWebhookSecretError` | `src/XinsiderCom0/Errors/RotateWebhookSecretError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### UpdateWebhook

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateWebhook(UpdateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `ApiV1WebhooksResponseWithoutHasMore`
- **Error**: `ApiException<UpdateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 409, 413, 415, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWebhookOperationRequest` | `src/XinsiderCom0/Requests/WebhooksApi/UpdateWebhookOperationRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `UpdateWebhookRequest` | `src/XinsiderCom0/Models/UpdateWebhookRequest.cs` |
| `ApiV1WebhooksResponseWithoutHasMore` | `src/XinsiderCom0/Models/ApiV1WebhooksResponseWithoutHasMore.cs` |
| `UpdateWebhookError` | `src/XinsiderCom0/Errors/UpdateWebhookError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

### VerifyWebhook

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `VerifyWebhook(VerifyWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `ApiV1WebhooksVerifyResponse`
- **Error**: `ApiException<VerifyWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiErrorModel([NotNullWhen(true)] out ApiErrorModel? value)` [400, 401, 402, 403, 404, 408, 413, 415, 422, 423, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyWebhookOperationRequest` | `src/XinsiderCom0/Requests/WebhooksApi/VerifyWebhookOperationRequest.cs` |
| `XQueryValidation` | `src/XinsiderCom0/Models/Enums/XQueryValidation.cs` |
| `VerifyWebhookRequest` | `src/XinsiderCom0/Models/VerifyWebhookRequest.cs` |
| `ApiV1WebhooksVerifyResponse` | `src/XinsiderCom0/Models/ApiV1WebhooksVerifyResponse.cs` |
| `VerifyWebhookError` | `src/XinsiderCom0/Errors/VerifyWebhookError.cs` |
| `ApiErrorModel` | `src/XinsiderCom0/Models/ApiErrorModel.cs` |

