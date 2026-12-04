using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// degraded means directional enrichment was unavailable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DirectionalSourceEdgeHunterBoard>))]
public sealed class DirectionalSourceEdgeHunterBoard : OpenStringEnum<DirectionalSourceEdgeHunterBoard>
{
    private DirectionalSourceEdgeHunterBoard(string value) : base(value)
    {
    }

    public static readonly DirectionalSourceEdgeHunterBoard Live = new("live");

    public static readonly DirectionalSourceEdgeHunterBoard Degraded = new("degraded");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onDegraded, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onDegraded, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
