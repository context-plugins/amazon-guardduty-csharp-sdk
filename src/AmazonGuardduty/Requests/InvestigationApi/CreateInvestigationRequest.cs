using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.InvestigationApi;

/// <summary>
/// The inputs of the CreateInvestigation operation.
/// </summary>
public sealed record CreateInvestigationRequest
{
    /// <summary>
    /// The unique ID of the GuardDuty detector for the account in which the investigation is created. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorInvestigationRequest? Body { get; init; }
}
