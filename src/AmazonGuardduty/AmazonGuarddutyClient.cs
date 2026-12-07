using System.Net.Http;
using AmazonGuardduty.Api;
using AmazonGuardduty.Core;
using AmazonGuardduty.Core.Configuration;
using AmazonGuardduty.Core.Logging;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon GuardDuty. 5 operation(s).
/// </summary>
public sealed class AmazonGuarddutyClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonGuarddutyClient(HttpClient httpClient, AmazonGuarddutyClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonGuarddutyClient/2017-11-28 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-11-28"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_GUARDDUTY_LOG"),
            "AmazonGuarddutyClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Admin Admin => field ??= new Admin(_rawClient, _server, _auth);

    public AdministratorApi AdministratorApi => field ??= new AdministratorApi(_rawClient, _server, _auth);

    public Association Association => field ??= new Association(_rawClient, _server, _auth);

    public CustomDetectionRule CustomDetectionRule => field ??= new CustomDetectionRule(_rawClient, _server, _auth);

    public Detector Detector => field ??= new Detector(_rawClient, _server, _auth);

    public Filter Filter => field ??= new Filter(_rawClient, _server, _auth);

    public Findings Findings => field ??= new Findings(_rawClient, _server, _auth);

    public InvestigationApi InvestigationApi => field ??= new InvestigationApi(_rawClient, _server, _auth);

    public InvitationApi InvitationApi => field ??= new InvitationApi(_rawClient, _server, _auth);

    public Ipset Ipset => field ??= new Ipset(_rawClient, _server, _auth);

    public MalwareProtectionPlan MalwareProtectionPlan =>
        field ??= new MalwareProtectionPlan(_rawClient, _server, _auth);

    public MalwareScanApi MalwareScanApi => field ??= new MalwareScanApi(_rawClient, _server, _auth);

    public MasterApi MasterApi => field ??= new MasterApi(_rawClient, _server, _auth);

    public MemberApi MemberApi => field ??= new MemberApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Publishingdestination Publishingdestination =>
        field ??= new Publishingdestination(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Threatentityset Threatentityset => field ??= new Threatentityset(_rawClient, _server, _auth);

    public Threatintelset Threatintelset => field ??= new Threatintelset(_rawClient, _server, _auth);

    public Trustedentityset Trustedentityset => field ??= new Trustedentityset(_rawClient, _server, _auth);
}
