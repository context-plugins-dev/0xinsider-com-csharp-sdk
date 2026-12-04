using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AdmissionGetEdgeHunter>))]
public sealed class AdmissionGetEdgeHunter : OpenStringEnum<AdmissionGetEdgeHunter>
{
    private AdmissionGetEdgeHunter(string value) : base(value)
    {
    }

    public static readonly AdmissionGetEdgeHunter MostHeld48H = new("most_held_48h");

    public TResult Match<TResult>(Func<TResult> onMostHeld48H, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MostHeld48H => onMostHeld48H(),
            _ => otherwise(Value)
        };

    public void Match(Action onMostHeld48H, Action<string> otherwise)
    {
        if (this == MostHeld48H) onMostHeld48H();
        else otherwise(Value);
    }
}
