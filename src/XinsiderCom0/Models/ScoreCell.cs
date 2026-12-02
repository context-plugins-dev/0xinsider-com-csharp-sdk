using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Models;

/// <summary>
/// One side's score in a single set. The verbatim provider text stays on the team's <c>score</c> string; this is the parsed form.
/// </summary>
public record ScoreCell
{
    /// <summary>
    /// Games won in this set.
    /// </summary>
    [JsonPropertyName("games")]
    public required int Games { get; init; }

    /// <summary>
    /// Tiebreak points won in this set. Omitted when the set had no tiebreak; absence and zero are different.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tiebreak")]
    public int? Tiebreak { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
