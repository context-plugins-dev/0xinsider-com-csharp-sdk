using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record CounterpartyExecution
{
    [JsonPropertyName("execution_id")]
    public required string ExecutionId { get; init; }

    /// <summary>
    /// Polymarket exchange contract that emitted the execution: <c>ctf_v2</c> the CTF Exchange v2, <c>neg_risk_ctf_v2</c> the Neg Risk CTF Exchange v2, <c>exchange_v3</c> ExchangeV3, which settles Polymarket Protocol V2 binary and neg-risk markets. Treat an unknown value as another exchange.
    /// </summary>
    [JsonPropertyName("exchange_family")]
    public required ExchangeFamily ExchangeFamily { get; init; }

    [JsonPropertyName("transaction_hash")]
    public required string TransactionHash { get; init; }

    [JsonPropertyName("orders_matched_log_index")]
    public required int OrdersMatchedLogIndex { get; init; }

    [JsonPropertyName("taker")]
    public required CounterpartyParticipant Taker { get; init; }

    [JsonPropertyName("makers")]
    public required IReadOnlyList<CounterpartyParticipant> Makers { get; init; }

    /// <summary>
    /// Stable cursor after the last maker included in the bounded inline page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("makers_next_cursor")]
    public string? MakersNextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
