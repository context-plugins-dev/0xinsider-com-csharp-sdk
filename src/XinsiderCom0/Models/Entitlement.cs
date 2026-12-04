using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record Entitlement
{
    [JsonPropertyName("paid_data_access")]
    public required PaidDataAccess PaidDataAccess
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When paid data access is lapsed, the caller should renew the subscription; otherwise null.
    /// </summary>
    [JsonPropertyName("recovery_action")]
    public string RecoveryAction { get; } = "renew_subscription";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
