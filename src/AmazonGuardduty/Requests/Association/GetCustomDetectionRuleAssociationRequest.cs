namespace AmazonGuardduty.Requests.Association;

/// <summary>
/// The inputs of the GetCustomDetectionRuleAssociation operation.
/// </summary>
public sealed record GetCustomDetectionRuleAssociationRequest
{
    /// <summary>
    /// The unique identifier for the custom detection rule.
    /// </summary>
    public required string RuleId { get; init; }

    /// <summary>
    /// The unique identifier for the association.
    /// </summary>
    public required string AssociationId { get; init; }
}
