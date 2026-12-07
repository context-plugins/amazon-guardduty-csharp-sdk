namespace AmazonGuardduty.Requests.Trustedentityset;

/// <summary>
/// The inputs of the DeleteTrustedEntitySet operation.
/// </summary>
public sealed record DeleteTrustedEntitySetRequest
{
    /// <summary>
    /// The unique ID of the detector associated with the trusted entity set resource. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID that helps GuardDuty identify which trusted entity set needs to be deleted.
    /// </summary>
    public required string TrustedEntitySetId { get; init; }
}
