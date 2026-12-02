using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Identifier for the policy recorded with this authorization. It does not replace the returned max_entry_price or expires_at. Existing grants retain their recorded values.
/// </summary>
[JsonConverter(typeof(IntEnumConverter<PolicyVersion>))]
public sealed record PolicyVersion : OpenIntEnum<PolicyVersion>
{
    private PolicyVersion(long value) : base(value)
    {
    }

    public static readonly PolicyVersion Value7 = new(7L);

    public static readonly PolicyVersion Value8 = new(8L);

    public TResult Match<TResult>(Func<TResult> onValue7, Func<TResult> onValue8, Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value7 => onValue7(),
            _ when this == Value8 => onValue8(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue7, Action onValue8, Action<long> otherwise)
    {
        if (this == Value7) onValue7();
        else if (this == Value8) onValue8();
        else otherwise(Value);
    }
}
