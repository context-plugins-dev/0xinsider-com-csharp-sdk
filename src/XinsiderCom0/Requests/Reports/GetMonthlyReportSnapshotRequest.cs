using System.ComponentModel.DataAnnotations;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Requests.Reports;

/// <summary>
/// The inputs of the GetMonthlyReportSnapshot operation.
/// </summary>
public sealed record GetMonthlyReportSnapshotRequest
{
    /// <summary>
    /// UTC report month in YYYY-MM format. A month that ends before 2024-03-01, the first day report data covers, or starts after tomorrow UTC returns 400 bad_request with error.param=month.
    /// </summary>
    [RegularExpression("^\\d{4}-\\d{2}$")]
    public required string Month { get; init; }

    /// <summary>
    /// Opt into strict query-name validation. The default is compatible: unknown names are ignored and reported in X-Query-Ignored. With strict, an unknown name returns 400 bad_request with error.reason unknown_query_parameter before the handler runs, including when its percent escape is incomplete.
    /// </summary>
    public XQueryValidation? XQueryValidation { get; init; }
}
