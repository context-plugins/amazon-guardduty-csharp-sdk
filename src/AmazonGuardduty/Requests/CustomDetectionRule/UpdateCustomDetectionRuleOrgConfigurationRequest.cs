using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.CustomDetectionRule;

/// <summary>
/// The inputs of the UpdateCustomDetectionRuleOrgConfiguration operation.
/// </summary>
public sealed record UpdateCustomDetectionRuleOrgConfigurationRequest
{
    /// <summary>
    /// The unique identifier for the custom detection rule.
    /// </summary>
    public required string RuleId { get; init; }

    public CustomDetectionRuleOrgConfigurationRequestUpdateCustomDetectionRuleOrgConfiguration? Body { get; init; }
}
