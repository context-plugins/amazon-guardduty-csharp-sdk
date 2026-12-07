using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.InvestigationApi;

/// <summary>
/// The inputs of the ListInvestigations operation.
/// </summary>
public sealed record ListInvestigationsRequest
{
    /// <summary>
    /// The unique ID of the GuardDuty detector whose investigations you want to list. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorInvestigationListRequest? Body { get; init; }
}
