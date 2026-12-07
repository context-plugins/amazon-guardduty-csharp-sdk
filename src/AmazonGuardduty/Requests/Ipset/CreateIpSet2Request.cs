using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Ipset;

/// <summary>
/// The inputs of the CreateIpSet2 operation.
/// </summary>
public sealed record CreateIpSet2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty account for which you want to create an IPSet. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorIpsetRequest? Body { get; init; }
}
