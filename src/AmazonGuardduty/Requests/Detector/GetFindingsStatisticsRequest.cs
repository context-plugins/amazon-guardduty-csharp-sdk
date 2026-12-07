using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the GetFindingsStatistics operation.
/// </summary>
public sealed record GetFindingsStatisticsRequest
{
    /// <summary>
    /// The ID of the detector whose findings statistics you want to retrieve. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorFindingsStatisticsRequest? Body { get; init; }
}
