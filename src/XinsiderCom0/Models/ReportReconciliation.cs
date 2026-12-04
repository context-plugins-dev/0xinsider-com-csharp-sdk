using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record ReportReconciliation
{
    [JsonPropertyName("volume_kind")]
    public string VolumeKind { get; } = "local_whale_activity_volume";

    /// <summary>
    /// Where the whale volume in this report is read from: the column name <c>whale_alerts.usdc_notional_num</c>, followed in parentheses by the reconciliation note the server attaches to it. The server has always sent the note with the name, so this is not a bare constant; match on the prefix, not the whole string.
    /// </summary>
    [JsonPropertyName("whale_volume_source")]
    public required string WhaleVolumeSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("notes")]
    public required string Notes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
