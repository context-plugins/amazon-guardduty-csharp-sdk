using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Trustedentityset;

/// <summary>
/// The inputs of the CreateTrustedEntitySet operation.
/// </summary>
public sealed record CreateTrustedEntitySetRequest
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty account for which you want to create a trusted entity set. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorTrustedentitysetRequest? Body { get; init; }
}
