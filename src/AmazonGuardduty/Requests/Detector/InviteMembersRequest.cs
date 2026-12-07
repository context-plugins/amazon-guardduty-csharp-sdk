using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the InviteMembers operation.
/// </summary>
public sealed record InviteMembersRequest
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty account with which you want to invite members. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorMemberInviteRequest? Body { get; init; }
}
