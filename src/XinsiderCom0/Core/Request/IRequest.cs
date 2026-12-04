using System.Net.Http;

namespace XinsiderCom0.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
