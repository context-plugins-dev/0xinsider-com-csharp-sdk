using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind1>))]
public sealed record Kind1 : OpenStringEnum<Kind1>
{
    private Kind1(string value) : base(value)
    {
    }

    public static readonly Kind1 Sports = new("sports");

    public static readonly Kind1 Esports = new("esports");

    public TResult Match<TResult>(Func<TResult> onSports, Func<TResult> onEsports, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sports => onSports(),
            _ when this == Esports => onEsports(),
            _ => otherwise(Value)
        };

    public void Match(Action onSports, Action onEsports, Action<string> otherwise)
    {
        if (this == Sports) onSports();
        else if (this == Esports) onEsports();
        else otherwise(Value);
    }
}
