using AmazonGuardduty.Core;
using AmazonGuardduty.Core.Authentication;
using AmazonGuardduty.Core.Authentication.ApiKey;

namespace AmazonGuardduty;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonGuarddutyClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_GUARDDUTY_SIGV4"));
    }
}
