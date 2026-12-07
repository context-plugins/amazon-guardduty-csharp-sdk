using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.MasterApi;

/// <summary>
/// The inputs of the AcceptInvitation2 operation.
/// </summary>
public sealed record AcceptInvitation2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty member account. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorMasterRequest? Body { get; init; }
}
