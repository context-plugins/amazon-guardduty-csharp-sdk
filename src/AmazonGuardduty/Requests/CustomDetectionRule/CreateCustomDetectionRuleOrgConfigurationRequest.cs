using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.CustomDetectionRule;

/// <summary>
/// The inputs of the CreateCustomDetectionRuleOrgConfiguration operation.
/// </summary>
public sealed record CreateCustomDetectionRuleOrgConfigurationRequest
{
    public CustomDetectionRuleOrgConfigurationRequest? Body { get; init; }
}
