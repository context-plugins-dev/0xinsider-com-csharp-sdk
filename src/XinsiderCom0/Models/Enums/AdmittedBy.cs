using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Which evaluation place in its sport the row took this refresh. most_held: a wider_holder place for up to 8 markets per sport kicking off within 24 hours, most graded holders first, kept until kickoff while the holder page still shows a card or could not be read; also every in_play row, whose places go most graded holders first. soonest_kickoff: a wider_holder place among the sport's 8 soonest kickoffs, which is not kept. emerging_pile rows carry their source wider_holder row's value. Filter on most_held to keep the most-held selection. most_held_48h: every row of an admission=most_held_48h response, which is that opt-in selection (up to 8 markets per sport within 48 hours, most graded holders first, recomputed every refresh), including a market a default place also evaluates; it never appears on a default response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdmittedBy>))]
public sealed record AdmittedBy : OpenStringEnum<AdmittedBy>
{
    private AdmittedBy(string value) : base(value)
    {
    }

    public static readonly AdmittedBy MostHeld = new("most_held");

    public static readonly AdmittedBy SoonestKickoff = new("soonest_kickoff");

    public static readonly AdmittedBy MostHeld48H = new("most_held_48h");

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
