using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the CreateSampleFindings operation.
/// </summary>
public sealed record CreateSampleFindingsRequest
{
    /// <summary>
    /// The ID of the detector for which you need to create sample findings. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorFindingsCreateRequest? Body { get; init; }
}
