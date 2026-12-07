using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the UpdateFindingsFeedback operation.
/// </summary>
public sealed record UpdateFindingsFeedbackRequest
{
    /// <summary>
    /// The ID of the detector that is associated with the findings for which you want to update the feedback. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorFindingsFeedbackRequest? Body { get; init; }
}
