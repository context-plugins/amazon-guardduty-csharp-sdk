using System.Threading;
using System.Threading.Tasks;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
