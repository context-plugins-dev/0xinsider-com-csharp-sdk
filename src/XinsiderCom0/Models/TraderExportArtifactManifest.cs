using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record TraderExportArtifactManifest
{
    /// <summary>
    /// Version of the artifact manifest contract.
    /// </summary>
    [JsonPropertyName("manifest_version")]
    public required string ManifestVersion { get; init; }

    /// <summary>
    /// Serialization used for the decompressed content.
    /// </summary>
    [JsonPropertyName("format")]
    public required Format1 Format { get; init; }

    /// <summary>
    /// Stable schema identifier for the selected serialization.
    /// </summary>
    [JsonPropertyName("schema_version")]
    public required SchemaVersion SchemaVersion { get; init; }

    /// <summary>
    /// Sections represented by the artifact. JSON and NDJSON carry the full envelope and trades; CSV carries trade rows only.
    /// </summary>
    [JsonPropertyName("coverage")]
    public required Coverage Coverage { get; init; }

    [JsonPropertyName("generation")]
    public required TraderExportGeneration Generation { get; init; }

    /// <summary>
    /// Number of trade rows written.
    /// </summary>
    [JsonPropertyName("row_count")]
    public required long RowCount { get; init; }

    /// <summary>
    /// Exact byte count of the decompressed content stream clients receive.
    /// </summary>
    [JsonPropertyName("content_size_bytes")]
    public required long ContentSizeBytes { get; init; }

    /// <summary>
    /// Lowercase SHA-256 of the decompressed content bytes.
    /// </summary>
    [JsonPropertyName("content_sha256")]
    [RegularExpression("^[0-9a-f]{64}$")]
    public required string ContentSha256 { get; init; }

    /// <summary>
    /// Exact byte count of the gzip-compressed bytes stored by the object provider.
    /// </summary>
    [JsonPropertyName("compressed_size_bytes")]
    public required long CompressedSizeBytes { get; init; }

    /// <summary>
    /// Lowercase SHA-256 of the stored gzip bytes; the multipart ETag is not used as this checksum.
    /// </summary>
    [JsonPropertyName("compressed_sha256")]
    [RegularExpression("^[0-9a-f]{64}$")]
    public required string CompressedSha256 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
