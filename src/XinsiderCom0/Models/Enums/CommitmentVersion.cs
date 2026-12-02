using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Explicit proof provenance: 1 retains historic eight-field canonical JSON; 2 binds stable pick_id and version without pick_rank.
/// </summary>
[JsonConverter(typeof(IntEnumConverter<CommitmentVersion>))]
public sealed record CommitmentVersion : OpenIntEnum<CommitmentVersion>
{
    private CommitmentVersion(long value) : base(value)
    {
    }

    public static readonly CommitmentVersion Value1 = new(1L);

    public static readonly CommitmentVersion Value2 = new(2L);

    public TResult Match<TResult>(Func<TResult> onValue1, Func<TResult> onValue2, Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value1 => onValue1(),
            _ when this == Value2 => onValue2(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue1, Action onValue2, Action<long> otherwise)
    {
        if (this == Value1) onValue1();
        else if (this == Value2) onValue2();
        else otherwise(Value);
    }
}
