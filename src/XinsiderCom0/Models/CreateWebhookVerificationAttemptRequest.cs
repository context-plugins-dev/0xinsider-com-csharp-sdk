using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace XinsiderCom0.Models;

public record CreateWebhookVerificationAttemptRequest
{
    /// <summary>
    /// The original one-time token returned by webhook creation or a URL change. Sent only in the request body and signed receiver challenge.
    /// </summary>
    [JsonPropertyName("verification_token")]
    [StringLength(255, MinimumLength = 1)]
    public required string VerificationToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
