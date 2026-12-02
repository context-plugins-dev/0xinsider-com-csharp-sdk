using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Stable schema identifier for the selected serialization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SchemaVersion>))]
public sealed record SchemaVersion : OpenStringEnum<SchemaVersion>
{
    private SchemaVersion(string value) : base(value)
    {
    }

    public static readonly SchemaVersion TraderExportJsonV1 = new("trader-export-json-v1");

    public static readonly SchemaVersion TraderExportNdjsonV1 = new("trader-export-ndjson-v1");

    public static readonly SchemaVersion TraderExportCsvV1 = new("trader-export-csv-v1");

    public TResult Match<TResult>(Func<TResult> onTraderExportJsonV1,
        Func<TResult> onTraderExportNdjsonV1,
        Func<TResult> onTraderExportCsvV1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TraderExportJsonV1 => onTraderExportJsonV1(),
            _ when this == TraderExportNdjsonV1 => onTraderExportNdjsonV1(),
            _ when this == TraderExportCsvV1 => onTraderExportCsvV1(),
            _ => otherwise(Value)
        };

    public void Match(Action onTraderExportJsonV1,
        Action onTraderExportNdjsonV1,
        Action onTraderExportCsvV1,
        Action<string> otherwise)
    {
        if (this == TraderExportJsonV1) onTraderExportJsonV1();
        else if (this == TraderExportNdjsonV1) onTraderExportNdjsonV1();
        else if (this == TraderExportCsvV1) onTraderExportCsvV1();
        else otherwise(Value);
    }
}
