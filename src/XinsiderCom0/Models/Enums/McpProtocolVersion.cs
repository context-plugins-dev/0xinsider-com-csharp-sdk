using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<McpProtocolVersion>))]
public sealed record McpProtocolVersion : OpenStringEnum<McpProtocolVersion>
{
    private McpProtocolVersion(string value) : base(value)
    {
    }

    public static readonly McpProtocolVersion _20251125 = new("2025-11-25");

    public static readonly McpProtocolVersion _20250618 = new("2025-06-18");

    public static readonly McpProtocolVersion _20250326 = new("2025-03-26");

    public static readonly McpProtocolVersion _20241105 = new("2024-11-05");

    public TResult Match<TResult>(Func<TResult> on_20251125,
        Func<TResult> on_20250618,
        Func<TResult> on_20250326,
        Func<TResult> on_20241105,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _20251125 => on_20251125(),
            _ when this == _20250618 => on_20250618(),
            _ when this == _20250326 => on_20250326(),
            _ when this == _20241105 => on_20241105(),
            _ => otherwise(Value)
        };

    public void Match(Action on_20251125,
        Action on_20250618,
        Action on_20250326,
        Action on_20241105,
        Action<string> otherwise)
    {
        if (this == _20251125) on_20251125();
        else if (this == _20250618) on_20250618();
        else if (this == _20250326) on_20250326();
        else if (this == _20241105) on_20241105();
        else otherwise(Value);
    }
}
