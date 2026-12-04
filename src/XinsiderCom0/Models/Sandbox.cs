using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Core.Validation;
using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Models;

public record Sandbox
{
    /// <summary>
    /// The sandbox V1 base URL. Every documented operation answers here with example data, except GET /api/v1/stream: a Server-Sent Events stream is a live connection rather than a body, so the sandbox answers it with 400.
    /// </summary>
    [JsonPropertyName("api_base_url")]
    [Format(FormatKind.Uri)]
    public required string ApiBaseUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A read to send with the key.
    /// </summary>
    [JsonPropertyName("first_request_url")]
    [Format(FormatKind.Uri)]
    public required string FirstRequestUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OpenAPI document, served by the sandbox.
    /// </summary>
    [JsonPropertyName("openapi_url")]
    [Format(FormatKind.Uri)]
    public required string OpenapiUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
