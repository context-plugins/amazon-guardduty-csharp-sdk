using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Findings;

/// <summary>
/// The inputs of the UpdateFindingsFeedback2 operation.
/// </summary>
public sealed record UpdateFindingsFeedback2Request
{
    /// <summary>
    /// The ID of the detector that is associated with the findings for which you want to update the feedback. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorFindingsFeedbackRequest? Body { get; init; }
}
