namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the DisassociateFromAdministratorAccount2 operation.
/// </summary>
public sealed record DisassociateFromAdministratorAccount2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty member account.
    /// </summary>
    public required string DetectorId { get; init; }
}
