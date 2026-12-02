using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Serialization used for the decompressed content.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format1>))]
public sealed record Format1 : OpenStringEnum<Format1>
{
    private Format1(string value) : base(value)
    {
    }

    public static readonly Format1 Json = new("json");

    public static readonly Format1 Ndjson = new("ndjson");

    public static readonly Format1 Csv = new("csv");

    public TResult Match<TResult>(Func<TResult> onJson,
        Func<TResult> onNdjson,
        Func<TResult> onCsv,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Ndjson => onNdjson(),
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onNdjson, Action onCsv, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Ndjson) onNdjson();
        else if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
