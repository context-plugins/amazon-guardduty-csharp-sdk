namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the GetFilter operation.
/// </summary>
public sealed record GetFilterRequest
{
    /// <summary>
    /// The unique ID of the detector that is associated with this filter. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The name of the filter you want to get.
    /// </summary>
    public required string FilterName { get; init; }
}
