using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Trustedentityset;

/// <summary>
/// The inputs of the UpdateTrustedEntitySet operation.
/// </summary>
public sealed record UpdateTrustedEntitySetRequest
{
    /// <summary>
    /// The unique ID of the GuardDuty detector associated with the threat entity set that you want to update. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The ID returned by GuardDuty after updating the trusted entity set resource.
    /// </summary>
    public required string TrustedEntitySetId { get; init; }

    public DetectorTrustedentitysetRequestUpdateTrustedEntitySet? Body { get; init; }
}
