namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the GetIpSet operation.
/// </summary>
public sealed record GetIpSetRequest
{
    /// <summary>
    /// The unique ID of the detector that is associated with the IPSet. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID of the IPSet to retrieve.
    /// </summary>
    public required string IpSetId { get; init; }
}
