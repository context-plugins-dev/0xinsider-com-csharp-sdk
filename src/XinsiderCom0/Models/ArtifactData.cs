using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Present only while status is ready: the stored object's identity, so a client can check the download it receives.
/// </summary>
public record ArtifactData
{
    /// <summary>
    /// Stable identity for this completed export artifact; unchanged when a temporary download URL is renewed.
    /// </summary>
    [JsonPropertyName("artifact_id")]
    public required string ArtifactId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The storage ETag of the object.
    /// </summary>
    [JsonPropertyName("etag")]
    public required string? Etag { get; init; }

    /// <summary>
    /// Bytes on the wire (gzip); file_size is the decompressed size.
    /// </summary>
    [JsonPropertyName("compressed_size_bytes")]
    public required long? CompressedSizeBytes { get; init; }

    [JsonPropertyName("content_type")]
    public string ContentType { get; } = "application/x-ndjson";

    [JsonPropertyName("content_encoding")]
    public string ContentEncoding { get; } = "gzip";

    /// <summary>
    /// Immutable source, window, replay handoff, count and hashes of both content and gzip bytes.
    /// </summary>
    [JsonPropertyName("manifest")]
    public required WhaleDatasetArtifactManifest? Manifest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
