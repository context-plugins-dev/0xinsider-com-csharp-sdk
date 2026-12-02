using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// ADDITIVE (#7209). The specific, actionable cause behind <c>code</c>, when there is one more specific than the code itself. <c>code</c> keeps its published values, so existing clients are unaffected; new clients branch on <c>reason</c>. Omitted when the code already says everything we know. pick_not_released: no Pick of the Day is published for the current product day; schedule one request against retry_at instead of polling. unknown_endpoint: the PATH is not a route on this API -- read GET /api/v1, do not retry. trader_not_tracked: the wallet is real and the URL is right, but the trader is not on the warm sync tier (the wallets we sync most often) -- stop asking for this wallet. market_out_of_scope (404 not_found, #27303): the market or event is real and the URL is right, but 0xinsider serves sports and esports markets only -- stop asking for this market; neither a retry nor another URL for it can succeed. cursor_expired: pagination went stale mid-walk -- re-request the first page and continue. read_model_warming: the requested endpoint cannot serve its read model yet; exact causes are endpoint-specific and can include a cold or contended refresh or a dependency that prevented refresh. database_unavailable: the API's database or its connection pool is temporarily unreachable (a connection-class failure, not a query fault); code stays rate_limit_unavailable, nothing is rate-limited, retry after Retry-After / retry_at. idempotency_in_progress: retain the exact Idempotency-Key and request body, then retry shortly. webhook_delivery_in_progress: retry the URL or signing-secret configuration change after the destination's active request completes. request_accounting_unavailable: accounting capacity is unavailable before the handler executes; retry after Retry-After / retry_at. sandbox_api_key: the credential is a sandbox key (oxi_sk_test_) from POST /api/v1/agents/register, which only the sandbox server accepts -- call the sandbox base URL with it, or get a live key or OAuth access token; do not retry it here. api_key_in_query: the key was sent as a ?token= query parameter, which no route reads because URLs land in logs and history; the key itself was not checked -- resend it as Authorization: Bearer. subscription_inactive: the key is valid but the account's Pro subscription has lapsed (402 subscription_required); permanent until a person reactivates at https://0xinsider.com/billing, which the message names -- stop retrying on a schedule and surface the link. The key owner is emailed once per lapse. monthly_quota_exceeded: the account has used the requests its plan includes for the UTC calendar month (429 rate_limited); retry_at and Retry-After name the first of next month, the only retry that can succeed, and the message names https://0xinsider.com/developers, where pay as you go for requests over the quota is turned on. The X-Monthly-Quota-Limit, X-Monthly-Quota-Remaining and X-Monthly-Quota-Reset headers on every authenticated response say how close the account is. invalid_query, invalid_path, invalid_body (400 bad_request, #16146): a query parameter, a path segment or the JSON body did not parse or does not fit the route's schema, so no handler ran; param names the field when the parser named one (a query key, a path segment, a JSON path such as traders[0], or body); fix the request, never retry it as sent. unsupported_media_type (415 bad_request, param content-type): send the body with Content-Type: application/json. payload_too_large (413 bad_request, param body): the body is over 1048576 bytes. method_not_allowed (405 bad_request): the path is a route but not with this method; the Allow header names the methods it serves. ip_rate_limited (429 rate_limited, #16380): the per-address budget every caller behind one IP shares, counted before authentication, is spent; not the key's own window, and the RateLimit-* headers describe that bucket. ip_throttled (429 rate_limited): the address is in a cooldown after sustained over-limit traffic; Retry-After is minutes to days, and a request before it does not shorten the cooldown. cold_read_limited (429 rate_limited, #28752): the account has used its share of cold reads on GET /api/v1/market/{condition_id}/holders, requests for a market whose roster is not cached, each of which walks Polymarket (6 a minute, in bursts of up to 400); not the per-minute window, so a cached market still answers, and the next cold read is admitted at Retry-After. max_plan_required (403 forbidden, #23085): the key is valid and its account is on Pro, but the route is part of Max (GET /api/v1/edge-hunter); every Pro route keeps working with the same key, so do not disable it. The message names https://0xinsider.com/pricing, where the account upgrades; a retry never clears it. endpoint_retired (410): this legacy sports endpoint no longer serves data. Migrate to GET /api/v1/edge-hunter; retrying the retired path cannot succeed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason10XinsiderComMarketsApi>))]
public sealed record Reason10XinsiderComMarketsApi : OpenStringEnum<Reason10XinsiderComMarketsApi>
{
    private Reason10XinsiderComMarketsApi(string value) : base(value)
    {
    }

    public static readonly Reason10XinsiderComMarketsApi CursorExpired = new("cursor_expired");

    public static readonly Reason10XinsiderComMarketsApi UnknownEndpoint = new("unknown_endpoint");

    public static readonly Reason10XinsiderComMarketsApi PickNotReleased = new("pick_not_released");

    public static readonly Reason10XinsiderComMarketsApi TraderNotTracked = new("trader_not_tracked");

    public static readonly Reason10XinsiderComMarketsApi MarketOutOfScope = new("market_out_of_scope");

    public static readonly Reason10XinsiderComMarketsApi ReadModelWarming = new("read_model_warming");

    public static readonly Reason10XinsiderComMarketsApi DatabaseUnavailable = new("database_unavailable");

    public static readonly Reason10XinsiderComMarketsApi RequestAccountingUnavailable = new(
        "request_accounting_unavailable");

    public static readonly Reason10XinsiderComMarketsApi IdempotencyInProgress = new("idempotency_in_progress");

    public static readonly Reason10XinsiderComMarketsApi WebhookDeliveryInProgress = new(
        "webhook_delivery_in_progress");

    public static readonly Reason10XinsiderComMarketsApi WebhookSecretRotationNotPrepared = new(
        "webhook_secret_rotation_not_prepared");

    public static readonly Reason10XinsiderComMarketsApi WebhookSecretRotationOverlapActive = new(
        "webhook_secret_rotation_overlap_active");

    public static readonly Reason10XinsiderComMarketsApi SandboxApiKey = new("sandbox_api_key");

    public static readonly Reason10XinsiderComMarketsApi ApiKeyInQuery = new("api_key_in_query");

    public static readonly Reason10XinsiderComMarketsApi SubscriptionInactive = new("subscription_inactive");

    public static readonly Reason10XinsiderComMarketsApi MonthlyQuotaExceeded = new("monthly_quota_exceeded");

    public static readonly Reason10XinsiderComMarketsApi InvalidQuery = new("invalid_query");

    public static readonly Reason10XinsiderComMarketsApi UnknownQueryParameter = new("unknown_query_parameter");

    public static readonly Reason10XinsiderComMarketsApi InvalidPath = new("invalid_path");

    public static readonly Reason10XinsiderComMarketsApi InvalidBody = new("invalid_body");

    public static readonly Reason10XinsiderComMarketsApi UnsupportedMediaType = new("unsupported_media_type");

    public static readonly Reason10XinsiderComMarketsApi PayloadTooLarge = new("payload_too_large");

    public static readonly Reason10XinsiderComMarketsApi MethodNotAllowed = new("method_not_allowed");

    public static readonly Reason10XinsiderComMarketsApi IpRateLimited = new("ip_rate_limited");

    public static readonly Reason10XinsiderComMarketsApi IpThrottled = new("ip_throttled");

    public static readonly Reason10XinsiderComMarketsApi ColdReadLimited = new("cold_read_limited");

    public static readonly Reason10XinsiderComMarketsApi ExportExpired = new("export_expired");

    public static readonly Reason10XinsiderComMarketsApi FreshnessCeilingUnsatisfied = new(
        "freshness_ceiling_unsatisfied");

    public static readonly Reason10XinsiderComMarketsApi MaxPlanRequired = new("max_plan_required");

    public static readonly Reason10XinsiderComMarketsApi EndpointRetired = new("endpoint_retired");

    public TResult Match<TResult>(Func<TResult> onCursorExpired,
        Func<TResult> onUnknownEndpoint,
        Func<TResult> onPickNotReleased,
        Func<TResult> onTraderNotTracked,
        Func<TResult> onMarketOutOfScope,
        Func<TResult> onReadModelWarming,
        Func<TResult> onDatabaseUnavailable,
        Func<TResult> onRequestAccountingUnavailable,
        Func<TResult> onIdempotencyInProgress,
        Func<TResult> onWebhookDeliveryInProgress,
        Func<TResult> onWebhookSecretRotationNotPrepared,
        Func<TResult> onWebhookSecretRotationOverlapActive,
        Func<TResult> onSandboxApiKey,
        Func<TResult> onApiKeyInQuery,
        Func<TResult> onSubscriptionInactive,
        Func<TResult> onMonthlyQuotaExceeded,
        Func<TResult> onInvalidQuery,
        Func<TResult> onUnknownQueryParameter,
        Func<TResult> onInvalidPath,
        Func<TResult> onInvalidBody,
        Func<TResult> onUnsupportedMediaType,
        Func<TResult> onPayloadTooLarge,
        Func<TResult> onMethodNotAllowed,
        Func<TResult> onIpRateLimited,
        Func<TResult> onIpThrottled,
        Func<TResult> onColdReadLimited,
        Func<TResult> onExportExpired,
        Func<TResult> onFreshnessCeilingUnsatisfied,
        Func<TResult> onMaxPlanRequired,
        Func<TResult> onEndpointRetired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CursorExpired => onCursorExpired(),
            _ when this == UnknownEndpoint => onUnknownEndpoint(),
            _ when this == PickNotReleased => onPickNotReleased(),
            _ when this == TraderNotTracked => onTraderNotTracked(),
            _ when this == MarketOutOfScope => onMarketOutOfScope(),
            _ when this == ReadModelWarming => onReadModelWarming(),
            _ when this == DatabaseUnavailable => onDatabaseUnavailable(),
            _ when this == RequestAccountingUnavailable => onRequestAccountingUnavailable(),
            _ when this == IdempotencyInProgress => onIdempotencyInProgress(),
            _ when this == WebhookDeliveryInProgress => onWebhookDeliveryInProgress(),
            _ when this == WebhookSecretRotationNotPrepared => onWebhookSecretRotationNotPrepared(),
            _ when this == WebhookSecretRotationOverlapActive => onWebhookSecretRotationOverlapActive(),
            _ when this == SandboxApiKey => onSandboxApiKey(),
            _ when this == ApiKeyInQuery => onApiKeyInQuery(),
            _ when this == SubscriptionInactive => onSubscriptionInactive(),
            _ when this == MonthlyQuotaExceeded => onMonthlyQuotaExceeded(),
            _ when this == InvalidQuery => onInvalidQuery(),
            _ when this == UnknownQueryParameter => onUnknownQueryParameter(),
            _ when this == InvalidPath => onInvalidPath(),
            _ when this == InvalidBody => onInvalidBody(),
            _ when this == UnsupportedMediaType => onUnsupportedMediaType(),
            _ when this == PayloadTooLarge => onPayloadTooLarge(),
            _ when this == MethodNotAllowed => onMethodNotAllowed(),
            _ when this == IpRateLimited => onIpRateLimited(),
            _ when this == IpThrottled => onIpThrottled(),
            _ when this == ColdReadLimited => onColdReadLimited(),
            _ when this == ExportExpired => onExportExpired(),
            _ when this == FreshnessCeilingUnsatisfied => onFreshnessCeilingUnsatisfied(),
            _ when this == MaxPlanRequired => onMaxPlanRequired(),
            _ when this == EndpointRetired => onEndpointRetired(),
            _ => otherwise(Value)
        };

    public void Match(Action onCursorExpired,
        Action onUnknownEndpoint,
        Action onPickNotReleased,
        Action onTraderNotTracked,
        Action onMarketOutOfScope,
        Action onReadModelWarming,
        Action onDatabaseUnavailable,
        Action onRequestAccountingUnavailable,
        Action onIdempotencyInProgress,
        Action onWebhookDeliveryInProgress,
        Action onWebhookSecretRotationNotPrepared,
        Action onWebhookSecretRotationOverlapActive,
        Action onSandboxApiKey,
        Action onApiKeyInQuery,
        Action onSubscriptionInactive,
        Action onMonthlyQuotaExceeded,
        Action onInvalidQuery,
        Action onUnknownQueryParameter,
        Action onInvalidPath,
        Action onInvalidBody,
        Action onUnsupportedMediaType,
        Action onPayloadTooLarge,
        Action onMethodNotAllowed,
        Action onIpRateLimited,
        Action onIpThrottled,
        Action onColdReadLimited,
        Action onExportExpired,
        Action onFreshnessCeilingUnsatisfied,
        Action onMaxPlanRequired,
        Action onEndpointRetired,
        Action<string> otherwise)
    {
        if (this == CursorExpired) onCursorExpired();
        else if (this == UnknownEndpoint) onUnknownEndpoint();
        else if (this == PickNotReleased) onPickNotReleased();
        else if (this == TraderNotTracked) onTraderNotTracked();
        else if (this == MarketOutOfScope) onMarketOutOfScope();
        else if (this == ReadModelWarming) onReadModelWarming();
        else if (this == DatabaseUnavailable) onDatabaseUnavailable();
        else if (this == RequestAccountingUnavailable) onRequestAccountingUnavailable();
        else if (this == IdempotencyInProgress) onIdempotencyInProgress();
        else if (this == WebhookDeliveryInProgress) onWebhookDeliveryInProgress();
        else if (this == WebhookSecretRotationNotPrepared) onWebhookSecretRotationNotPrepared();
        else if (this == WebhookSecretRotationOverlapActive) onWebhookSecretRotationOverlapActive();
        else if (this == SandboxApiKey) onSandboxApiKey();
        else if (this == ApiKeyInQuery) onApiKeyInQuery();
        else if (this == SubscriptionInactive) onSubscriptionInactive();
        else if (this == MonthlyQuotaExceeded) onMonthlyQuotaExceeded();
        else if (this == InvalidQuery) onInvalidQuery();
        else if (this == UnknownQueryParameter) onUnknownQueryParameter();
        else if (this == InvalidPath) onInvalidPath();
        else if (this == InvalidBody) onInvalidBody();
        else if (this == UnsupportedMediaType) onUnsupportedMediaType();
        else if (this == PayloadTooLarge) onPayloadTooLarge();
        else if (this == MethodNotAllowed) onMethodNotAllowed();
        else if (this == IpRateLimited) onIpRateLimited();
        else if (this == IpThrottled) onIpThrottled();
        else if (this == ColdReadLimited) onColdReadLimited();
        else if (this == ExportExpired) onExportExpired();
        else if (this == FreshnessCeilingUnsatisfied) onFreshnessCeilingUnsatisfied();
        else if (this == MaxPlanRequired) onMaxPlanRequired();
        else if (this == EndpointRetired) onEndpointRetired();
        else otherwise(Value);
    }
}
