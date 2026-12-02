using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// durable for canonical daily, ISO-week, and monthly snapshot identities; ephemeral for explicit weekly from/to ranges, which are recomputed within a bounded 31-day window and never persisted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Storage>))]
public sealed record Storage : OpenStringEnum<Storage>
{
    private Storage(string value) : base(value)
    {
    }

    public static readonly Storage Durable = new("durable");

    public static readonly Storage Ephemeral = new("ephemeral");

    public TResult Match<TResult>(Func<TResult> onDurable,
        Func<TResult> onEphemeral,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Durable => onDurable(),
            _ when this == Ephemeral => onEphemeral(),
            _ => otherwise(Value)
        };

    public void Match(Action onDurable, Action onEphemeral, Action<string> otherwise)
    {
        if (this == Durable) onDurable();
        else if (this == Ephemeral) onEphemeral();
        else otherwise(Value);
    }
}
