namespace AmazonGuardduty.Requests.Trustedentityset;

/// <summary>
/// The inputs of the GetTrustedEntitySet operation.
/// </summary>
public sealed record GetTrustedEntitySetRequest
{
    /// <summary>
    /// The unique ID of the GuardDuty detector associated with this trusted entity set.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID that helps GuardDuty identify the trusted entity set.
    /// </summary>
    public required string TrustedEntitySetId { get; init; }
}
