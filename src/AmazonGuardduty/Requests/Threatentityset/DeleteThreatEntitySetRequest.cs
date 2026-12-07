namespace AmazonGuardduty.Requests.Threatentityset;

/// <summary>
/// The inputs of the DeleteThreatEntitySet operation.
/// </summary>
public sealed record DeleteThreatEntitySetRequest
{
    /// <summary>
    /// The unique ID of the detector associated with the threat entity set resource. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID that helps GuardDuty identify which threat entity set needs to be deleted.
    /// </summary>
    public required string ThreatEntitySetId { get; init; }
}
