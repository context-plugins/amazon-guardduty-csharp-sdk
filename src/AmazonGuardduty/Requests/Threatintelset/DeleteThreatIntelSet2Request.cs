namespace AmazonGuardduty.Requests.Threatintelset;

/// <summary>
/// The inputs of the DeleteThreatIntelSet2 operation.
/// </summary>
public sealed record DeleteThreatIntelSet2Request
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
