namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the DeleteDetector operation.
/// </summary>
public sealed record DeleteDetectorRequest
{
    /// <summary>
    /// The unique ID of the detector that you want to delete. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }
}
