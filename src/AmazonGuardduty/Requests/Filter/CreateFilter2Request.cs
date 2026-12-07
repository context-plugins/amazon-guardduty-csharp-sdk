using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Filter;

/// <summary>
/// The inputs of the CreateFilter2 operation.
/// </summary>
public sealed record CreateFilter2Request
{
    /// <summary>
    /// The detector ID associated with the GuardDuty account for which you want to create a filter. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorFilterRequest? Body { get; init; }
}
