using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Operations;

/// <summary>
/// The inputs of the GetCoverageStatistics2 operation.
/// </summary>
public sealed record GetCoverageStatistics2Request
{
    /// <summary>
    /// The unique ID of the GuardDuty detector. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorCoverageStatisticsRequest? Body { get; init; }
}
