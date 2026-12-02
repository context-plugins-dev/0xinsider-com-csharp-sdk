using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The markets the file's trades and markets sections hold: sports and esports markets only (export_metadata.scope_note in a JSON or NDJSON file names the sections that still cover every market). Absent on a file written before 2026-10-22, which holds every market; a submit never reuses such a file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProductScope>))]
public sealed record ProductScope : OpenStringEnum<ProductScope>
{
    private ProductScope(string value) : base(value)
    {
    }

    public static readonly ProductScope SportsEsportsV1 = new("sports_esports_v1");

    public TResult Match<TResult>(Func<TResult> onSportsEsportsV1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SportsEsportsV1 => onSportsEsportsV1(),
            _ => otherwise(Value)
        };

    public void Match(Action onSportsEsportsV1, Action<string> otherwise)
    {
        if (this == SportsEsportsV1) onSportsEsportsV1();
        else otherwise(Value);
    }
}
