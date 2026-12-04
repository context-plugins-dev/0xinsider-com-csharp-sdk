using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record WhaleDatasetArtifactManifest
{
    /// <summary>
    /// Version of the artifact manifest contract.
    /// </summary>
    [JsonPropertyName("manifest_version")]
    public required string ManifestVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("format")]
    public string Format { get; } = "ndjson";

    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; } = "whale_dataset_v1";

    [JsonPropertyName("coverage")]
    public string Coverage { get; } = "best_effort_detected_whale_alerts";

    [JsonPropertyName("generation")]
    public required WhaleDatasetGeneration Generation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required string ContentSha256
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required string CompressedSha256
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
