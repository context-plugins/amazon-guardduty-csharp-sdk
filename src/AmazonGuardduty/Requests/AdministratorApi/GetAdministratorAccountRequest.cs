namespace AmazonGuardduty.Requests.AdministratorApi;

/// <summary>
/// The inputs of the GetAdministratorAccount operation.
/// </summary>
public sealed record GetAdministratorAccountRequest
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty member account.
    /// </summary>
    public required string DetectorId { get; init; }
}
