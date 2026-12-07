using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the UpdateFilter operation.
/// </summary>
public sealed record UpdateFilterRequest
{
    /// <summary>
    /// The unique ID of the detector that specifies the GuardDuty service where you want to update a filter. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The name of the filter.
    /// </summary>
    public required string FilterName { get; init; }

    public DetectorFilterRequestUpdateFilter? Body { get; init; }
}
