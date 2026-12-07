using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Findings;

/// <summary>
/// The inputs of the UnarchiveFindings2 operation.
/// </summary>
public sealed record UnarchiveFindings2Request
{
    /// <summary>
    /// The ID of the detector associated with the findings to unarchive. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorFindingsUnarchiveRequest? Body { get; init; }
}
