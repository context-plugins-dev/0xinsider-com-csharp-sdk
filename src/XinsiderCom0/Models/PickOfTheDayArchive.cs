using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

public record PickOfTheDayArchive
{
    /// <summary>
    /// Published Pick of the Day selections that have not been withdrawn, newest first by pick_date and then pick_rank within each product day. Withdrawn rows stay excluded after settlement.
    /// </summary>
    [JsonPropertyName("picks")]
    public required IReadOnlyList<PickOfTheDayArchiveEntry> Picks { get; init; }

    /// <summary>
    /// One entry per product day that has a published pick included in the archive, newest first, in the same order as picks. Each carries that day's net units, accumulated in the same backend pass and behind the same visibility gate as hit_rate.unit_score, so both cover the same population of picks. Re-adding the day totals reproduces hit_rate.unit_score to display precision rather than bit-for-bit, since that re-associates the floating-point sum.
    /// </summary>
    [JsonPropertyName("days")]
    public required IReadOnlyList<PickOfTheDayArchiveDay> Days { get; init; }

    [JsonPropertyName("hit_rate")]
    public required PickOfTheDayHitRate HitRate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
