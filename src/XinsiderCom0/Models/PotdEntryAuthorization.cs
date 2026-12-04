using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Returned entry permission bound to the named market, token and outcome. Honor the immutable max_entry_price and expires_at, and quote a current executable book for the actual stake. The submitted order price must remain within the returned limit; fills may be lower. Fees are separate, and this grant does not guarantee liquidity, execution or positive expected value.
/// </summary>
public record PotdEntryAuthorization
{
    [JsonPropertyName("version")]
    public int Version { get; } = 1;

    [JsonPropertyName("authorization_id")]
    public required Guid AuthorizationId { get; init; }

    /// <summary>
    /// Identifier for the policy recorded with this authorization. It does not replace the returned max_entry_price or expires_at. Existing grants retain their recorded values.
    /// </summary>
    [JsonPropertyName("policy_version")]
    public required PolicyVersion PolicyVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("token_id")]
    public required string TokenId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outcome_index")]
    public required OutcomeIndex OutcomeIndex
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Canonical sport bucket, not display_category.
    /// </summary>
    [JsonPropertyName("category")]
    public required string Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exact provider parent event ID, or provider event ID when no parent exists.
    /// </summary>
    [JsonPropertyName("canonical_event_id")]
    public required string CanonicalEventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Maximum authorized order price as an exact decimal string, excluding fees. Quote a current executable book for the actual stake and keep the submitted order price at or below this bound. Actual fills may be lower; this limit does not guarantee a fill or define fair probability.
    /// </summary>
    [JsonPropertyName("max_entry_price")]
    public required string MaxEntryPrice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Selected-token best ask from the recorded reference book at issuance. This is a reference quote, not the authorized order-price limit; use max_entry_price for that limit.
    /// </summary>
    [JsonPropertyName("reference_best_ask")]
    public required string ReferenceBestAsk
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reference_book_hash")]
    public required string ReferenceBookHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reference_book_at")]
    public required DateTimeOffset ReferenceBookAt { get; init; }

    [JsonPropertyName("issued_at")]
    public required DateTimeOffset IssuedAt { get; init; }

    /// <summary>
    /// Authorization expiry timestamp. Existing grants do not extend; an expired authorization cannot authorize a new automated entry.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
