using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the GetMemberDetectors operation.
/// </summary>
public sealed record GetMemberDetectorsRequest
{
    /// <summary>
    /// The detector ID for the administrator account. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorMemberDetectorGetRequest? Body { get; init; }
}
