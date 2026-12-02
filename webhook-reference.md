# Webhooks

> Source: [XinsiderCom0WebhookParser](src/XinsiderCom0/Webhooks/XinsiderCom0WebhookParser.cs)

## Usage

```csharp
var webhookRequest = await WebhookRequest.FromStream(requestBody, requestHeaders, cancellationToken);

var evt = parser.Parse(webhookRequest);

if (evt.Payload.TryGetLargeTradeInsertedV2Request(out var largeTradeInsertedV2Request))
{
    // TODO: Handle 'largeTradeInsertedV2Request' of type LargeTradeInsertedV2Request
}
else if (evt.Payload.TryGetLargeTradesInsertedRequest(out var largeTradesInsertedRequest))
{
    // TODO: Handle 'largeTradesInsertedRequest' of type LargeTradesInsertedRequest
}
else if (evt.Payload.TryGetWhaleTradesInsertedRequest(out var whaleTradesInsertedRequest))
{
    // TODO: Handle 'whaleTradesInsertedRequest' of type WhaleTradesInsertedRequest
}
else if (evt.Payload.TryGetLiveSportsUpdatedRequest(out var liveSportsUpdatedRequest))
{
    // TODO: Handle 'liveSportsUpdatedRequest' of type LiveSportsUpdatedRequest
}
else if (evt.Payload.TryGetTraderSyncedRequest(out var traderSyncedRequest))
{
    // TODO: Handle 'traderSyncedRequest' of type TraderSyncedRequest
}
else if (evt.Payload.TryGetWhaleTraderSyncedRequest(out var whaleTraderSyncedRequest))
{
    // TODO: Handle 'whaleTraderSyncedRequest' of type WhaleTraderSyncedRequest
}
else if (evt.Payload.TryGetLargePositionsUpdatedRequest(out var largePositionsUpdatedRequest))
{
    // TODO: Handle 'largePositionsUpdatedRequest' of type LargePositionsUpdatedRequest
}
else if (evt.Payload.TryGetWalletGradeChangedRequest(out var walletGradeChangedRequest))
{
    // TODO: Handle 'walletGradeChangedRequest' of type WalletGradeChangedRequest
}
else if (evt.Payload.TryGetSuspiciousTradeFlaggedRequest(out var suspiciousTradeFlaggedRequest))
{
    // TODO: Handle 'suspiciousTradeFlaggedRequest' of type SuspiciousTradeFlaggedRequest
}
else if (evt.Payload.TryGetInsiderRadarFlagRaisedRequest(out var insiderRadarFlagRaisedRequest))
{
    // TODO: Handle 'insiderRadarFlagRaisedRequest' of type InsiderRadarFlagRaisedRequest
}
else if (evt.Payload.TryGetSharpMoneyFlowDetectedRequest(out var sharpMoneyFlowDetectedRequest))
{
    // TODO: Handle 'sharpMoneyFlowDetectedRequest' of type SharpMoneyFlowDetectedRequest
}
else if (evt.Payload.TryGetSmartMoneyFlowDetectedRequest(out var smartMoneyFlowDetectedRequest))
{
    // TODO: Handle 'smartMoneyFlowDetectedRequest' of type SmartMoneyFlowDetectedRequest
}
else if (evt.Payload.TryGetExportJobReadyRequest(out var exportJobReadyRequest))
{
    // TODO: Handle 'exportJobReadyRequest' of type ExportJobReadyRequest
}
else if (evt.Payload.TryGetExportJobFailedRequest(out var exportJobFailedRequest))
{
    // TODO: Handle 'exportJobFailedRequest' of type ExportJobFailedRequest
}
else if (evt.Payload.TryGetExportJobExpiredRequest(out var exportJobExpiredRequest))
{
    // TODO: Handle 'exportJobExpiredRequest' of type ExportJobExpiredRequest
}
else if (evt.Payload.TryGetExportJobCancelledRequest(out var exportJobCancelledRequest))
{
    // TODO: Handle 'exportJobCancelledRequest' of type ExportJobCancelledRequest
}
else
{
    // A payload this SDK does not model: evt.Payload.TryGetUnknown(out var raw) carries the body.
}
```

## Forward compatibility

The parser has no discriminator, so the body's shape is the only signal. A body that matches no modeled schema does not fail the delivery: it lands in the union's Unknown arm, `evt.Payload.TryGetUnknown(out JsonElement raw)`, and re-serializes verbatim, and so does a known event whose body is malformed.

`evt.Payload.Match(onLargeTradeInsertedV2Request: …, onLargeTradesInsertedRequest: …, onWhaleTradesInsertedRequest: …, onLiveSportsUpdatedRequest: …, onTraderSyncedRequest: …, onWhaleTraderSyncedRequest: …, onLargePositionsUpdatedRequest: …, onWalletGradeChangedRequest: …, onSuspiciousTradeFlaggedRequest: …, onInsiderRadarFlagRaisedRequest: …, onSharpMoneyFlowDetectedRequest: …, onSmartMoneyFlowDetectedRequest: …, onExportJobReadyRequest: …, onExportJobFailedRequest: …, onExportJobExpiredRequest: …, onExportJobCancelledRequest: …, otherwise: …)` handles every payload exhaustively: one arm per payload model in the order above, then the Unknown arm.

<details>
<summary><code>large_trade_inserted_v2</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One durable Polymarket large trade with a stable event ID and event-time trade facts. Filtered subscriptions receive matching trades without a follow-up feed request; replay uses GET /api/v1/events/feed/since with its own cursor.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[LargeTradeInsertedV2Request](src/XinsiderCom0/Models/LargeTradeInsertedV2Request.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>large_trades_inserted</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when new large trades are ingested. Successor spelling of whale_trades_inserted: the same event, delivered as `type: large_trades_inserted` to an endpoint that registered this name.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[LargeTradesInsertedRequest](src/XinsiderCom0/Models/LargeTradesInsertedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>whale_trades_inserted</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when new large trades are ingested. Deprecated spelling of large_trades_inserted: until its sunset on 2027-02-01 (#29352), an endpoint registered under this name keeps receiving `type: whale_trades_inserted`; subscribe to large_trades_inserted instead.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[WhaleTradesInsertedRequest](src/XinsiderCom0/Models/WhaleTradesInsertedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>live_sports_updated</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires on a bounded per-game pulse when a live game's scores, status, period or live/ended state moves. At most one delivery per game per 20 seconds; a live or ended transition is never coalesced away; the game clock alone never fires one.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[LiveSportsUpdatedRequest](src/XinsiderCom0/Models/LiveSportsUpdatedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>trader_synced</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires after a tracked trader finishes syncing and has a fresh grade. Successor spelling of whale_trader_synced: the same event, delivered as `type: trader_synced` to an endpoint that registered this name.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[TraderSyncedRequest](src/XinsiderCom0/Models/TraderSyncedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>whale_trader_synced</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires after a tracked trader finishes syncing and has a fresh grade. Deprecated spelling of trader_synced: until its sunset on 2027-02-01 (#29352), an endpoint registered under this name keeps receiving `type: whale_trader_synced`; subscribe to trader_synced instead.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[WhaleTraderSyncedRequest](src/XinsiderCom0/Models/WhaleTraderSyncedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>large_positions_updated</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when new large positions are detected or refreshed.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[LargePositionsUpdatedRequest](src/XinsiderCom0/Models/LargePositionsUpdatedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>wallet_grade_changed</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when a wallet's grade transitions on a Pass-2 re-grade.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[WalletGradeChangedRequest](src/XinsiderCom0/Models/WalletGradeChangedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>suspicious_trade_flagged</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires the first time a trade's suspicion score crosses the flag threshold. Successor spelling of insider_radar_flag_raised: the same event, delivered as `type: suspicious_trade_flagged` to an endpoint that registered this name.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[SuspiciousTradeFlaggedRequest](src/XinsiderCom0/Models/SuspiciousTradeFlaggedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>insider_radar_flag_raised</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires the first time a trade's suspicion score crosses the flag threshold. Deprecated spelling of suspicious_trade_flagged: until its sunset on 2027-02-01 (#29352), an endpoint registered under this name keeps receiving `type: insider_radar_flag_raised`; subscribe to suspicious_trade_flagged instead.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[InsiderRadarFlagRaisedRequest](src/XinsiderCom0/Models/InsiderRadarFlagRaisedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>sharp_money_flow_detected</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when ranked-trader net flow on a market crosses the sharp-money flow threshold (up or down). Successor spelling of smart_money_flow_detected: the same event, delivered as `type: sharp_money_flow_detected` to an endpoint that registered this name.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[SharpMoneyFlowDetectedRequest](src/XinsiderCom0/Models/SharpMoneyFlowDetectedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>smart_money_flow_detected</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when ranked-trader net flow on a market crosses the sharp-money flow threshold (up or down). Deprecated spelling of sharp_money_flow_detected: until its sunset on 2027-02-01 (#29352), an endpoint registered under this name keeps receiving `type: smart_money_flow_detected`; subscribe to sharp_money_flow_detected instead.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[SmartMoneyFlowDetectedRequest](src/XinsiderCom0/Models/SmartMoneyFlowDetectedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>export_job_ready</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when an owner's asynchronous trader export is ready to download.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[ExportJobReadyRequest](src/XinsiderCom0/Models/ExportJobReadyRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>export_job_failed</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when an owner's asynchronous trader export reaches a terminal failed state.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[ExportJobFailedRequest](src/XinsiderCom0/Models/ExportJobFailedRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>export_job_expired</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when an owner's completed trader export reaches its retention boundary.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[ExportJobExpiredRequest](src/XinsiderCom0/Models/ExportJobExpiredRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>export_job_cancelled</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fires when an owner's asynchronous trader export stops because its owner cancelled it.

</dd>
</dl>

### Payload

<dl>
<dd>

<code>[ExportJobCancelledRequest](src/XinsiderCom0/Models/ExportJobCancelledRequest.cs)</code>

</dd>
</dl>

</dd>
</dl>

</details>

