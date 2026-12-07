using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Findings;

/// <summary>
/// The inputs of the GetFindings2 operation.
/// </summary>
public sealed record GetFindings2Request
{
    /// <summary>
    /// The ID of the detector that specifies the GuardDuty service whose findings you want to retrieve. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorFindingsGetRequest? Body { get; init; }
}
