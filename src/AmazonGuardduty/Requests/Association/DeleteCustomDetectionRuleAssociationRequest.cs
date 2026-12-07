namespace AmazonGuardduty.Requests.Association;

/// <summary>
/// The inputs of the DeleteCustomDetectionRuleAssociation operation.
/// </summary>
public sealed record DeleteCustomDetectionRuleAssociationRequest
{
    /// <summary>
    /// The unique identifier for the custom detection rule.
    /// </summary>
    public required string RuleId { get; init; }

    /// <summary>
    /// The unique identifier for the association to delete.
    /// </summary>
    public required string AssociationId { get; init; }
}
