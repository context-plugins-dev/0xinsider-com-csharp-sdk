using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Tennis tour this competitor belongs to. Present for every tennis entry whether or not <c>headshot</c> resolved, so a consumer can tell a tennis player with no photo from a non-tennis team. Absent for every other sport. Only <c>atp</c> and <c>wta</c> name a gender; the ITF World Tennis Tour runs men's and women's events and the provider does not say which, so <c>itf</c> means tennis with gender unknown.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Tour>))]
public sealed record Tour : OpenStringEnum<Tour>
{
    private Tour(string value) : base(value)
    {
    }

    public static readonly Tour Atp = new("atp");

    public static readonly Tour Wta = new("wta");

    public static readonly Tour Itf = new("itf");

    public TResult Match<TResult>(Func<TResult> onAtp,
        Func<TResult> onWta,
        Func<TResult> onItf,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Atp => onAtp(),
            _ when this == Wta => onWta(),
            _ when this == Itf => onItf(),
            _ => otherwise(Value)
        };

    public void Match(Action onAtp, Action onWta, Action onItf, Action<string> otherwise)
    {
        if (this == Atp) onAtp();
        else if (this == Wta) onWta();
        else if (this == Itf) onItf();
        else otherwise(Value);
    }
}
