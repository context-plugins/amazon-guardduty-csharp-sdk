using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Association;

/// <summary>
/// The inputs of the UpdateCustomDetectionRuleAssociation operation.
/// </summary>
public sealed record UpdateCustomDetectionRuleAssociationRequest
{
    /// <summary>
    /// The unique identifier for the custom detection rule.
    /// </summary>
    public required string RuleId { get; init; }

    /// <summary>
    /// The unique identifier for the association to update.
    /// </summary>
    public required string AssociationId { get; init; }

    public CustomDetectionRuleRuleAssociationRequest? Body { get; init; }
}
