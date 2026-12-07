using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.CustomDetectionRule;

/// <summary>
/// The inputs of the CreateCustomDetectionRuleAssociation operation.
/// </summary>
public sealed record CreateCustomDetectionRuleAssociationRequest
{
    public CustomDetectionRuleAssociationRequest? Body { get; init; }
}
