using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Operations;

/// <summary>
/// The inputs of the ListCoverage2 operation.
/// </summary>
public sealed record ListCoverage2Request
{
    /// <summary>
    /// The unique ID of the detector whose coverage details you want to retrieve. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorCoverageRequest? Body { get; init; }
}
