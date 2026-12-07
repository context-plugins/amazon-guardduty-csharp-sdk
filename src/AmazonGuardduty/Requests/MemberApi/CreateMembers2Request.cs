using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.MemberApi;

/// <summary>
/// The inputs of the CreateMembers2 operation.
/// </summary>
public sealed record CreateMembers2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty account for which you want to associate member accounts. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorMemberRequest? Body { get; init; }
}
