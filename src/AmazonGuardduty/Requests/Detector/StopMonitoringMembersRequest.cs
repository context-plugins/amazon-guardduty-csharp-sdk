using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the StopMonitoringMembers operation.
/// </summary>
public sealed record StopMonitoringMembersRequest
{
    /// <summary>
    /// The unique ID of the detector associated with the GuardDuty administrator account that is monitoring member accounts. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorMemberStopRequest? Body { get; init; }
}
