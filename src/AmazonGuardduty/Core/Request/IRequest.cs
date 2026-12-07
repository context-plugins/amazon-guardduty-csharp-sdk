using System.Net.Http;

namespace AmazonGuardduty.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
