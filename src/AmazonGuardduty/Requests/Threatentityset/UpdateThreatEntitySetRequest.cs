using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Threatentityset;

/// <summary>
/// The inputs of the UpdateThreatEntitySet operation.
/// </summary>
public sealed record UpdateThreatEntitySetRequest
{
    /// <summary>
    /// The unique ID of the GuardDuty detector associated with the threat entity set that you want to update. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The ID returned by GuardDuty after updating the threat entity set resource.
    /// </summary>
    public required string ThreatEntitySetId { get; init; }

    public DetectorThreatentitysetRequestUpdateThreatEntitySet? Body { get; init; }
}
