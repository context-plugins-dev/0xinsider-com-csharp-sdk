using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.OneOf;

namespace XinsiderCom0.Models;

public record ApiV1PickOfTheDayLedgerResponseGetPickOfTheDayLedgerEntry
{
    [JsonPropertyName("object")]
    public string Object { get; } = "pick_of_the_day_ledger_entry";

    /// <summary>
    /// One ledger entry. Read <c>state</c> to know which shape you have; the three are disjoint.
    /// </summary>
    [JsonPropertyName("data")]
    public required PickOfTheDayLedgerEntry Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
