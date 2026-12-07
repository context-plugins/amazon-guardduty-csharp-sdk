using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Operations;

/// <summary>
/// The inputs of the GetUsageStatistics2 operation.
/// </summary>
public sealed record GetUsageStatistics2Request
{
    /// <summary>
    /// The ID of the detector that specifies the GuardDuty service whose usage statistics you want to retrieve. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorUsageStatisticsRequest? Body { get; init; }
}
