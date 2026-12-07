using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.CustomDetectionRule;

/// <summary>
/// The inputs of the ListCustomDetectionRules operation.
/// </summary>
public sealed record ListCustomDetectionRulesRequest
{
    public CustomDetectionRuleRuleRequest? Body { get; init; }
}
