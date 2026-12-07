using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Threatintelset;

/// <summary>
/// The inputs of the UpdateThreatIntelSet2 operation.
/// </summary>
public sealed record UpdateThreatIntelSet2Request
{
    /// <summary>
    /// The detectorID that specifies the GuardDuty service whose ThreatIntelSet you want to update. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique ID that specifies the ThreatIntelSet that you want to update.
    /// </summary>
    public required string ThreatIntelSetId { get; init; }

    public DetectorThreatintelsetRequestUpdateThreatIntelSet? Body { get; init; }
}
