using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// What to do next: poll the status route after poll_after_s, follow the download route, or submit a new export. Published beside status so a status value added later does not strand a client.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NextAction>))]
public sealed record NextAction : OpenStringEnum<NextAction>
{
    private NextAction(string value) : base(value)
    {
    }

    public static readonly NextAction Poll = new("poll");

    public static readonly NextAction Download = new("download");

    public static readonly NextAction Resubmit = new("resubmit");

    public TResult Match<TResult>(Func<TResult> onPoll,
        Func<TResult> onDownload,
        Func<TResult> onResubmit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Poll => onPoll(),
            _ when this == Download => onDownload(),
            _ when this == Resubmit => onResubmit(),
            _ => otherwise(Value)
        };

    public void Match(Action onPoll, Action onDownload, Action onResubmit, Action<string> otherwise)
    {
        if (this == Poll) onPoll();
        else if (this == Download) onDownload();
        else if (this == Resubmit) onResubmit();
        else otherwise(Value);
    }
}
