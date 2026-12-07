namespace AmazonGuardduty.Requests.CustomDetectionRule;

/// <summary>
/// The inputs of the GetCustomDetectionRule operation.
/// </summary>
public sealed record GetCustomDetectionRuleRequest
{
    /// <summary>
    /// The unique identifier for the custom detection rule.
    /// </summary>
    public required string RuleId { get; init; }
}
