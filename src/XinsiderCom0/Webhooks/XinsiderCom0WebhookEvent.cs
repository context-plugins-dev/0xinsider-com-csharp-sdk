using XinsiderCom0.Core.Webhooks;

namespace XinsiderCom0.Webhooks;

public record XinsiderCom0WebhookEvent : WebhookEvent<XinsiderCom0EventPayload>
{
    internal XinsiderCom0WebhookEvent(XinsiderCom0EventPayload payload) : base(payload)
    {
    }
}
