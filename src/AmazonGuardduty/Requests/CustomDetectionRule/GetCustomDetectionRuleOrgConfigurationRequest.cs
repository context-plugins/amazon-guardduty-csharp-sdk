using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Requests.CustomDetectionRule;

/// <summary>
/// The inputs of the GetCustomDetectionRuleOrgConfiguration operation.
/// </summary>
public sealed record GetCustomDetectionRuleOrgConfigurationRequest
{
    /// <summary>
    /// The unique identifier for the custom detection rule.
    /// </summary>
    public required string RuleId { get; init; }

    /// <summary>
    /// The execution mode of the organization configuration to retrieve. Valid values: LIVE | DRY_RUN.
    /// </summary>
    public required ModeVariantAqzxpl Mode { get; init; }
}
