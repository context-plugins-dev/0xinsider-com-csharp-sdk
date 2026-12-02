using XinsiderCom0.Core.Validation.Attributes;

namespace XinsiderCom0.Requests.Traders;

/// <summary>
/// The inputs of the GetWhaleDatasetStatus operation.
/// </summary>
public sealed record GetWhaleDatasetStatusRequest
{
    /// <summary>
    /// Dataset job ID returned by submit; another owner or a trader export returns 404.
    /// </summary>
    [Minimum(1)]
    public required long JobId { get; init; }
}
