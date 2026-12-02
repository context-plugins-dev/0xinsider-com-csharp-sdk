using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ReportSourceRange
{
    [JsonPropertyName("start_date")]
    public required DateTimeOffset StartDate { get; init; }

    [JsonPropertyName("end_date")]
    public required DateTimeOffset EndDate { get; init; }

    [JsonPropertyName("timezone")]
    public string Timezone { get; } = "UTC";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
