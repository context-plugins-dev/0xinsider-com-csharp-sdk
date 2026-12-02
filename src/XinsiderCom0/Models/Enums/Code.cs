using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// FROZEN: an existing value never changes meaning. request_timeout (408, #16146) was added the way insufficient_scope was: the handler did not answer inside the server's 30-second timeout. Retry-After and retry_at ride on it only for a safe method (GET, HEAD); a timed-out mutation may have completed, so check its state and reuse its Idempotency-Key.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed record Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code BadRequest = new("bad_request");

    public static readonly Code InvalidApiKey = new("invalid_api_key");

    public static readonly Code SubscriptionRequired = new("subscription_required");

    public static readonly Code Forbidden = new("forbidden");

    public static readonly Code InsufficientScope = new("insufficient_scope");

    public static readonly Code NotFound = new("not_found");

    public static readonly Code AccountLocked = new("account_locked");

    public static readonly Code RateLimited = new("rate_limited");

    public static readonly Code RateLimitUnavailable = new("rate_limit_unavailable");

    public static readonly Code InternalError = new("internal_error");

    public static readonly Code RequestTimeout = new("request_timeout");

    public static readonly Code EndpointRetired = new("endpoint_retired");

    public TResult Match<TResult>(Func<TResult> onBadRequest,
        Func<TResult> onInvalidApiKey,
        Func<TResult> onSubscriptionRequired,
        Func<TResult> onForbidden,
        Func<TResult> onInsufficientScope,
        Func<TResult> onNotFound,
        Func<TResult> onAccountLocked,
        Func<TResult> onRateLimited,
        Func<TResult> onRateLimitUnavailable,
        Func<TResult> onInternalError,
        Func<TResult> onRequestTimeout,
        Func<TResult> onEndpointRetired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BadRequest => onBadRequest(),
            _ when this == InvalidApiKey => onInvalidApiKey(),
            _ when this == SubscriptionRequired => onSubscriptionRequired(),
            _ when this == Forbidden => onForbidden(),
            _ when this == InsufficientScope => onInsufficientScope(),
            _ when this == NotFound => onNotFound(),
            _ when this == AccountLocked => onAccountLocked(),
            _ when this == RateLimited => onRateLimited(),
            _ when this == RateLimitUnavailable => onRateLimitUnavailable(),
            _ when this == InternalError => onInternalError(),
            _ when this == RequestTimeout => onRequestTimeout(),
            _ when this == EndpointRetired => onEndpointRetired(),
            _ => otherwise(Value)
        };

    public void Match(Action onBadRequest,
        Action onInvalidApiKey,
        Action onSubscriptionRequired,
        Action onForbidden,
        Action onInsufficientScope,
        Action onNotFound,
        Action onAccountLocked,
        Action onRateLimited,
        Action onRateLimitUnavailable,
        Action onInternalError,
        Action onRequestTimeout,
        Action onEndpointRetired,
        Action<string> otherwise)
    {
        if (this == BadRequest) onBadRequest();
        else if (this == InvalidApiKey) onInvalidApiKey();
        else if (this == SubscriptionRequired) onSubscriptionRequired();
        else if (this == Forbidden) onForbidden();
        else if (this == InsufficientScope) onInsufficientScope();
        else if (this == NotFound) onNotFound();
        else if (this == AccountLocked) onAccountLocked();
        else if (this == RateLimited) onRateLimited();
        else if (this == RateLimitUnavailable) onRateLimitUnavailable();
        else if (this == InternalError) onInternalError();
        else if (this == RequestTimeout) onRequestTimeout();
        else if (this == EndpointRetired) onEndpointRetired();
        else otherwise(Value);
    }
}
