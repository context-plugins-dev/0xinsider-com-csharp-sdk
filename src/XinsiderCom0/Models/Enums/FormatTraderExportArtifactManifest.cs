using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Serialization used for the decompressed content.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatTraderExportArtifactManifest>))]
public sealed class FormatTraderExportArtifactManifest : OpenStringEnum<FormatTraderExportArtifactManifest>
{
    private FormatTraderExportArtifactManifest(string value) : base(value)
    {
    }

    public static readonly FormatTraderExportArtifactManifest Json = new("json");

    public static readonly FormatTraderExportArtifactManifest Ndjson = new("ndjson");

    public static readonly FormatTraderExportArtifactManifest Csv = new("csv");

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
