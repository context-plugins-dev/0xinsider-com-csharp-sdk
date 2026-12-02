using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Consistency>))]
public sealed record Consistency : OpenStringEnum<Consistency>
{
    private Consistency(string value) : base(value)
    {
    }

    public static readonly Consistency Live = new("live");

    public static readonly Consistency Snapshot = new("snapshot");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onSnapshot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Snapshot => onSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onSnapshot, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Snapshot) onSnapshot();
        else otherwise(Value);
    }
}
