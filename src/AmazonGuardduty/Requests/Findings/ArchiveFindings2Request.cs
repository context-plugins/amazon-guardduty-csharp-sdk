using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Findings;

/// <summary>
/// The inputs of the ArchiveFindings2 operation.
/// </summary>
public sealed record ArchiveFindings2Request
{
    /// <summary>
    /// The ID of the detector that specifies the GuardDuty service whose findings you want to archive. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorFindingsArchiveRequest? Body { get; init; }
}
