using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.MemberApi;

/// <summary>
/// The inputs of the UpdateMemberDetectors2 operation.
/// </summary>
public sealed record UpdateMemberDetectors2Request
{
    /// <summary>
    /// The detector ID of the administrator account. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorMemberDetectorUpdateRequest? Body { get; init; }
}
