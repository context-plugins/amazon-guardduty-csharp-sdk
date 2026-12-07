using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.MemberApi;

/// <summary>
/// The inputs of the StartMonitoringMembers2 operation.
/// </summary>
public sealed record StartMonitoringMembers2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty administrator account associated with the member accounts to monitor. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorMemberStartRequest? Body { get; init; }
}
