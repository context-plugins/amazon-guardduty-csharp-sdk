using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Threatintelset;

/// <summary>
/// The inputs of the CreateThreatIntelSet2 operation.
/// </summary>
public sealed record CreateThreatIntelSet2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty account for which you want to create a threatIntelSet. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorThreatintelsetRequest? Body { get; init; }
}
