using XinsiderCom0.Models;

namespace XinsiderCom0.Requests.Traders;

/// <summary>
/// The inputs of the SubmitWhaleDataset operation.
/// </summary>
public sealed record SubmitWhaleDatasetRequest
{
    /// <summary>
    /// Finite past [from, to) window up to 31 days, with optional stable source filters. Identical live normalized requests reuse their job without another reservation. A failed or expired job can be resubmitted.
    /// </summary>
    public required ApiV1DatasetsWhaleTradesRequest Body { get; init; }
}
