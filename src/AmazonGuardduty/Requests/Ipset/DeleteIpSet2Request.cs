namespace AmazonGuardduty.Requests.Ipset;

/// <summary>
/// The inputs of the DeleteIpSet2 operation.
/// </summary>
public sealed record DeleteIpSet2Request
{
    /// <summary>
    /// The unique ID of the detector associated with the IPSet. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID of the IPSet to delete.
    /// </summary>
    public required string IpSetId { get; init; }
}
