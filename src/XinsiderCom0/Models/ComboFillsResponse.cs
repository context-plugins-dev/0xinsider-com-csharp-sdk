using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record ComboFillsResponse
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("data")]
    public required IReadOnlyList<ComboFill> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sort")]
    public required Sort Sort
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("window")]
    public required Window Window
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("limit")]
    public required long Limit { get; init; }

    [JsonPropertyName("coverage")]
    public required ComboCoverage Coverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A continuation is available based on page fullness. Its next page may be empty.
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// Exclusive block_number:log_index continuation for recent ordering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Continuation offset for largest or payout ordering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_offset")]
    public long? NextOffset { get; init; }

    [JsonPropertyName("meta")]
    public required ResponseMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Not computed for combo fill pages; omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public int? Total { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComboFillsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Data.ValueEquals(other.Data)
            && Sort.ValueEquals(other.Sort)
            && Window.ValueEquals(other.Window)
            && Limit.ValueEquals(other.Limit)
            && Coverage.ValueEquals(other.Coverage)
            && HasMore.ValueEquals(other.HasMore)
            && NextCursor.ValueEquals(other.NextCursor)
            && NextOffset.ValueEquals(other.NextOffset)
            && Meta.ValueEquals(other.Meta)
            && Total.ValueEquals(other.Total)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Data);
        hash.AddValue(Sort);
        hash.AddValue(Window);
        hash.AddValue(Limit);
        hash.AddValue(Coverage);
        hash.AddValue(HasMore);
        hash.AddValue(NextCursor);
        hash.AddValue(NextOffset);
        hash.AddValue(Meta);
        hash.AddValue(Total);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
