namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the GetThreatIntelSet operation.
/// </summary>
public sealed record GetThreatIntelSetRequest
{
    /// <summary>
    /// The unique ID of the detector that is associated with the threatIntelSet. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID of the threatIntelSet that you want to get.
    /// </summary>
    public required string ThreatIntelSetId { get; init; }
}
