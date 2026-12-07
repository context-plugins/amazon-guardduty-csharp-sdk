namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the DeleteThreatIntelSet operation.
/// </summary>
public sealed record DeleteThreatIntelSetRequest
{
    /// <summary>
    /// The unique ID of the detector that is associated with the threatIntelSet. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID of the threatIntelSet that you want to delete.
    /// </summary>
    public required string ThreatIntelSetId { get; init; }
}
