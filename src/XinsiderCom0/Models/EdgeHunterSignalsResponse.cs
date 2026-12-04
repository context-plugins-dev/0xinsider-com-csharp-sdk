using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// Full Edge Hunter signals list envelope. The view literal distinguishes advanced collections, including empty pages.
/// </summary>
public record EdgeHunterSignalsResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("view")]
    public string View { get; } = "signals";

    [JsonPropertyName("data")]
    public required IReadOnlyList<EdgeHunterRankedSignal> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public int? Total { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Normalized axes requested with a selector or category; omitted on an unselected default read.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selection")]
    public EdgeHunterSelectionVariantKmgtju? Selection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EdgeHunterSignalsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && View.ValueEquals(other.View)
            && Data.ValueEquals(other.Data)
            && HasMore.ValueEquals(other.HasMore)
            && NextCursor.ValueEquals(other.NextCursor)
            && Total.ValueEquals(other.Total)
            && Meta.ValueEquals(other.Meta)
            && Selection.ValueEquals(other.Selection)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(View);
        hash.AddValue(Data);
        hash.AddValue(HasMore);
        hash.AddValue(NextCursor);
        hash.AddValue(Total);
        hash.AddValue(Meta);
        hash.AddValue(Selection);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
