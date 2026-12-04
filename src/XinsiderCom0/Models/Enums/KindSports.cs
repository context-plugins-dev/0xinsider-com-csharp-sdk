using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindSports>))]
public sealed class KindSports : OpenStringEnum<KindSports>
{
    private KindSports(string value) : base(value)
    {
    }

    public static readonly KindSports Sports = new("sports");

    public static readonly KindSports Esports = new("esports");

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
