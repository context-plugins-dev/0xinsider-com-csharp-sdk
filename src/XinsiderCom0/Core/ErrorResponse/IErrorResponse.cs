using System.Threading;
using System.Threading.Tasks;
using XinsiderCom0.Core.Models;

namespace XinsiderCom0.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
