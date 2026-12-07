namespace AmazonGuardduty.Requests.InvestigationApi;

/// <summary>
/// The inputs of the GetInvestigation operation.
/// </summary>
public sealed record GetInvestigationRequest
{
    /// <summary>
    /// The unique ID of the GuardDuty detector associated with the investigation. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The unique identifier of the investigation to retrieve.
    /// </summary>
    public required string InvestigationId { get; init; }
}
