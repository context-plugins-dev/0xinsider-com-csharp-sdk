using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using XinsiderCom0.Core.Extensions;
using XinsiderCom0.Core.Models;
using XinsiderCom0.Models.Enums;

namespace XinsiderCom0.Models;

public record CounterpartyExecution
{
    [JsonPropertyName("execution_id")]
    public required string ExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Polymarket exchange contract that emitted the execution: <c>ctf_v2</c> the CTF Exchange v2, <c>neg_risk_ctf_v2</c> the Neg Risk CTF Exchange v2, <c>exchange_v3</c> ExchangeV3, which settles Polymarket Protocol V2 binary and neg-risk markets. Treat an unknown value as another exchange.
    /// </summary>
    [JsonPropertyName("exchange_family")]
    public required ExchangeFamily ExchangeFamily
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("transaction_hash")]
    public required string TransactionHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("orders_matched_log_index")]
    public required int OrdersMatchedLogIndex { get; init; }

    [JsonPropertyName("taker")]
    public required CounterpartyParticipant Taker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("makers")]
    public required IReadOnlyList<CounterpartyParticipant> Makers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Stable cursor after the last maker included in the bounded inline page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("makers_next_cursor")]
    public string? MakersNextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CounterpartyExecution? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionId.ValueEquals(other.ExecutionId)
            && ExchangeFamily.ValueEquals(other.ExchangeFamily)
            && TransactionHash.ValueEquals(other.TransactionHash)
            && OrdersMatchedLogIndex.ValueEquals(other.OrdersMatchedLogIndex)
            && Taker.ValueEquals(other.Taker)
            && Makers.ValueEquals(other.Makers)
            && MakersNextCursor.ValueEquals(other.MakersNextCursor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecutionId);
        hash.AddValue(ExchangeFamily);
        hash.AddValue(TransactionHash);
        hash.AddValue(OrdersMatchedLogIndex);
        hash.AddValue(Taker);
        hash.AddValue(Makers);
        hash.AddValue(MakersNextCursor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
