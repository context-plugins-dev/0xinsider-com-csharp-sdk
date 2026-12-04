using System.Text.Json;
using XinsiderCom0.Core.Webhooks;

namespace XinsiderCom0.Webhooks;

public sealed class XinsiderCom0WebhookParser : WebhookEventParser<XinsiderCom0WebhookEvent>
{
    private readonly JsonSerializerOptions _serializerOptions = new() { RespectNullableAnnotations = true };

    protected override XinsiderCom0WebhookEvent CreateEvent(JsonElement root, WebhookRequest request) =>
        new(ReadPayload<XinsiderCom0EventPayload>(root, _serializerOptions));
}
