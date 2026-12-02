using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Enum;

namespace XinsiderCom0.Models.Enums;

/// <summary>
/// Omitted while the pick is pending; once it settles, why the site withdrew it from its track record, or null when the pick counts. provider_game_cancelled: Polymarket marked the game Cancelled while the pick was pending. published_after_kickoff: the pick was published at or after its game started, including a suspended match that resumed later, so it was never a pre-game pick; this can be set after the pick settled. A withdrawn pick stays here with its real outcome, but the site's record leaves it out of every count and money figure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WithdrawalReason>))]
public sealed record WithdrawalReason : OpenStringEnum<WithdrawalReason>
{
    private WithdrawalReason(string value) : base(value)
    {
    }

    public static readonly WithdrawalReason ProviderGameCancelled = new("provider_game_cancelled");

    public static readonly WithdrawalReason PublishedAfterKickoff = new("published_after_kickoff");

    public TResult Match<TResult>(Func<TResult> onProviderGameCancelled,
        Func<TResult> onPublishedAfterKickoff,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProviderGameCancelled => onProviderGameCancelled(),
            _ when this == PublishedAfterKickoff => onPublishedAfterKickoff(),
            _ => otherwise(Value)
        };

    public void Match(Action onProviderGameCancelled, Action onPublishedAfterKickoff, Action<string> otherwise)
    {
        if (this == ProviderGameCancelled) onProviderGameCancelled();
        else if (this == PublishedAfterKickoff) onPublishedAfterKickoff();
        else otherwise(Value);
    }
}
