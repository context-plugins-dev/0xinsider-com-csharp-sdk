using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Traders;

/// <summary>
/// The inputs of the SubmitTraderExport operation.
/// </summary>
public sealed record SubmitTraderExportRequest
{
    /// <summary>
    /// Trader wallet address (0x...), known trader username-style lookup, or trd_-prefixed trader ID emitted by this API.
    /// </summary>
    public required string Address { get; init; }

    /// <summary>
    /// Output serialization. json = full envelope document (default); ndjson = full envelope as line 1 then one trade object per line; csv = flat trades rows only.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// true: do not reuse a finished, running or reconciling job; only a queued job is reused, so the file is a snapshot read after this submit. Consumes quota when nothing is queued. Default false.
    /// </summary>
    public bool Fresh { get; init; } = false;

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
