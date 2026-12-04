using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

/// <summary>
/// Representation parameters applied to this body. Present only when the request sent <c>from</c>, <c>to</c> or <c>sections</c>; omitted otherwise, which is what keeps a no-parameter response identical to the one this route served before the parameters existed.
/// </summary>
public record View0XinsiderComTradersApi
{
    /// <summary>
    /// Inclusive UTC lower bound applied to the daily series; null when the request left the series unbounded below.
    /// </summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset? From { get; init; }

    /// <summary>
    /// Inclusive UTC upper bound applied to the daily series; null when the request left the series unbounded above.
    /// </summary>
    [JsonPropertyName("to")]
    public required DateTimeOffset? To { get; init; }

    /// <summary>
    /// Sections this body carries, in the order the object publishes them, whatever order the query listed.
    /// </summary>
    [JsonPropertyName("sections")]
    public required IReadOnlyList<Section> Sections
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Points in the full stored daily series, before the window. Compare with entries_in_window to tell a clipped chart from a wallet that really has that many days.
    /// </summary>
    [JsonPropertyName("entries_total")]
    public required int EntriesTotal { get; init; }

    /// <summary>
    /// Points of the daily series inside the window. Equal to entries_total when no bound narrowed it, and reported whether or not entries was among the requested sections.
    /// </summary>
    [JsonPropertyName("entries_in_window")]
    public required int EntriesInWindow { get; init; }

    /// <summary>
    /// The last daily point strictly before <c>from</c>: the cumulative baseline the window was cut away from. null when the request set no lower bound, or when the window starts at or before the first stored point and the slice already begins at the start of the history. Cumulative values in <c>entries</c> and <c>drawdown</c> are never rebased to the window, so this is the figure to subtract for a window-relative change.
    /// </summary>
    [JsonPropertyName("anchor")]
    public required Anchor? Anchor { get; init; }

    public virtual bool Equals(View0XinsiderComTradersApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return From.ValueEquals(other.From)
            && To.ValueEquals(other.To)
            && Sections.ValueEquals(other.Sections)
            && EntriesTotal.ValueEquals(other.EntriesTotal)
            && EntriesInWindow.ValueEquals(other.EntriesInWindow)
            && Anchor.ValueEquals(other.Anchor);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(From);
        hash.AddValue(To);
        hash.AddValue(Sections);
        hash.AddValue(EntriesTotal);
        hash.AddValue(EntriesInWindow);
        hash.AddValue(Anchor);

        return hash.ToHashCode();
    }
}
