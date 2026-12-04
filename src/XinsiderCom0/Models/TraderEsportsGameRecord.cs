using System;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record TraderEsportsGameRecord
{
    /// <summary>
    /// The game, by the same name every holder chip carries in category_win_rate_game: LoL, CS2, Dota 2, Valorant, Call of Duty, Honor of Kings, Mobile Legends: Bang Bang, Overwatch, Rainbow Six Siege, Rocket League or StarCraft II. Match a chip to this row by string equality.
    /// </summary>
    [JsonPropertyName("game")]
    public required string Game
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Polymarket series slug the record is keyed on: league-of-legends, counter-strike, dota-2, valorant, call-of-duty, honor-of-kings, mobile-legends-bang-bang, overwatch, rainbow-six-siege, rocket-league or starcraft-2. The stable key; game is the label.
    /// </summary>
    [JsonPropertyName("series_slug")]
    public required string SeriesSlug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Markets in this game the wallet closed with a profit.
    /// </summary>
    [JsonPropertyName("wins")]
    public required int Wins { get; init; }

    /// <summary>
    /// Markets in this game it closed with a profit or a loss. A subset of the parent Esports record's decided: the two are read from the same daily rebuild.
    /// </summary>
    [JsonPropertyName("decided")]
    public required int Decided { get; init; }

    /// <summary>
    /// wins / decided in [0,1], truncated to four decimals. Null when status is not_enough_data.
    /// </summary>
    [JsonPropertyName("win_rate")]
    public required double? WinRate { get; init; }

    /// <summary>
    /// The same rule as the parent record: measured when decided cleared min_decided_for_win_rate, not_enough_data when the counts are real but the sample is under the floor. A chip on a market in this game shows this row's rate when it is measured and the Esports bucket's otherwise.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusTraderEsportsGameRecord Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
