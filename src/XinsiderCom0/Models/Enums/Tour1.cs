using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The player ranking tour.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Tour1>))]
public sealed record Tour1 : OpenStringEnum<Tour1>
{
    private Tour1(string value) : base(value)
    {
    }

    public static readonly Tour1 Atp = new("atp");

    public static readonly Tour1 Wta = new("wta");

    public TResult Match<TResult>(Func<TResult> onAtp, Func<TResult> onWta, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Atp => onAtp(),
            _ when this == Wta => onWta(),
            _ => otherwise(Value)
        };

    public void Match(Action onAtp, Action onWta, Action<string> otherwise)
    {
        if (this == Atp) onAtp();
        else if (this == Wta) onWta();
        else otherwise(Value);
    }
}
