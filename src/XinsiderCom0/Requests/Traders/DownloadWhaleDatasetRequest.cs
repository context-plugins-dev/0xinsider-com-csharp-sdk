using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Requests.Traders;

/// <summary>
/// The inputs of the DownloadWhaleDataset operation.
/// </summary>
public sealed record DownloadWhaleDatasetRequest
{
    /// <summary>
    /// Dataset job ID returned by submit; another owner or a trader export returns 404.
    /// </summary>
    [Minimum(1)]
    public required long JobId { get; init; }
}
