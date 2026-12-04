using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record TraderExportGeneration
{
    /// <summary>
    /// Opaque generation identity selected for the coherent read snapshot.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("selected_at")]
    public required DateTimeOffset SelectedAt { get; init; }

    [JsonPropertyName("consistency")]
    public string Consistency { get; } = "repeatable_read";

    [JsonPropertyName("source_watermarks")]
    public required TraderExportSourceWatermarks SourceWatermarks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The markets the file's trades and markets sections hold: sports and esports markets only (export_metadata.scope_note in a JSON or NDJSON file names the sections that still cover every market). Absent on a file written before 2026-10-22, which holds every market; a submit never reuses such a file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_scope")]
    public ProductScope? ProductScope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
