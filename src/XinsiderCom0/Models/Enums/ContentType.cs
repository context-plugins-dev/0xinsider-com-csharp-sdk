using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContentType>))]
public sealed record ContentType : OpenStringEnum<ContentType>
{
    private ContentType(string value) : base(value)
    {
    }

    public static readonly ContentType ApplicationJson = new("application/json");

    public static readonly ContentType ApplicationXNdjson = new("application/x-ndjson");

    public static readonly ContentType TextCsv = new("text/csv");

    public TResult Match<TResult>(Func<TResult> onApplicationJson,
        Func<TResult> onApplicationXNdjson,
        Func<TResult> onTextCsv,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplicationJson => onApplicationJson(),
            _ when this == ApplicationXNdjson => onApplicationXNdjson(),
            _ when this == TextCsv => onTextCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicationJson, Action onApplicationXNdjson, Action onTextCsv, Action<string> otherwise)
    {
        if (this == ApplicationJson) onApplicationJson();
        else if (this == ApplicationXNdjson) onApplicationXNdjson();
        else if (this == TextCsv) onTextCsv();
        else otherwise(Value);
    }
}
