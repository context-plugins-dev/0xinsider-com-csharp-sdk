using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// The departed card's admitted_by: most_held_48h on an admission=most_held_48h response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdmittedByEdgeHunterObservationDeparture>))]
public sealed class AdmittedByEdgeHunterObservationDeparture : OpenStringEnum<AdmittedByEdgeHunterObservationDeparture>
{
    private AdmittedByEdgeHunterObservationDeparture(string value) : base(value)
    {
    }

    public static readonly AdmittedByEdgeHunterObservationDeparture MostHeld = new("most_held");

    public static readonly AdmittedByEdgeHunterObservationDeparture SoonestKickoff = new("soonest_kickoff");

    public static readonly AdmittedByEdgeHunterObservationDeparture MostHeld48H = new("most_held_48h");

    public TResult Match<TResult>(Func<TResult> onMostHeld,
        Func<TResult> onSoonestKickoff,
        Func<TResult> onMostHeld48H,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MostHeld => onMostHeld(),
            _ when this == SoonestKickoff => onSoonestKickoff(),
            _ when this == MostHeld48H => onMostHeld48H(),
            _ => otherwise(Value)
        };

    public void Match(Action onMostHeld, Action onSoonestKickoff, Action onMostHeld48H, Action<string> otherwise)
    {
        if (this == MostHeld) onMostHeld();
        else if (this == SoonestKickoff) onSoonestKickoff();
        else if (this == MostHeld48H) onMostHeld48H();
        else otherwise(Value);
    }
}
