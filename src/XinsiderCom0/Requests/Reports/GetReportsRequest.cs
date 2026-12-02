using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Reports;

/// <summary>
/// The inputs of the GetReports operation.
/// </summary>
public sealed record GetReportsRequest
{
    /// <summary>
    /// Report granularity selector.
    /// </summary>
    public required Granularity Granularity { get; init; }

    /// <summary>
    /// Period token for the granularity. daily: UTC date YYYY-MM-DD. weekly: ISO week YYYY-WW for a durable canonical snapshot, or a from,to YYYY-MM-DD pair for an exact ephemeral range limited to 31 inclusive UTC days. A wider explicit range returns 400 invalid_query. monthly: UTC month YYYY-MM. A period that ends before 2024-03-01, the first day report data covers, or starts after tomorrow UTC returns 400 bad_request with error.param=period.
    /// </summary>
    [MinLength(1)]
    public required string Period { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
