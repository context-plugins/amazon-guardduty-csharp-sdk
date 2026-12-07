using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Ipset;

/// <summary>
/// The inputs of the UpdateIpSet2 operation.
/// </summary>
public sealed record UpdateIpSet2Request
{
    /// <summary>
    /// The detectorID that specifies the GuardDuty service whose IPSet you want to update. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID that specifies the IPSet that you want to update.
    /// </summary>
    public required string IpSetId { get; init; }

    public DetectorIpsetRequestUpdateIpSet? Body { get; init; }
}
