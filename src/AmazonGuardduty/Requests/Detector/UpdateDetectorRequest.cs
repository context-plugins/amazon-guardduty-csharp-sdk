using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the UpdateDetector operation.
/// </summary>
public sealed record UpdateDetectorRequest
{
    /// <summary>
    /// The unique ID of the detector to update. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorRequestUpdateDetector? Body { get; init; }
}
