using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Threatentityset;

/// <summary>
/// The inputs of the CreateThreatEntitySet operation.
/// </summary>
public sealed record CreateThreatEntitySetRequest
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty account for which you want to create a threat entity set. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorThreatentitysetRequest? Body { get; init; }
}
