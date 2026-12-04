using XinsiderCom0.Core.Webhooks;

namespace XinsiderCom0.Webhooks;

public sealed class XinsiderCom0WebhookEvent : WebhookEvent<XinsiderCom0EventPayload>
{
    internal XinsiderCom0WebhookEvent(XinsiderCom0EventPayload payload) : base(payload)
    {
    }
}
