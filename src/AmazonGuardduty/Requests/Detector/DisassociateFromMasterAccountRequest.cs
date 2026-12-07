namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the DisassociateFromMasterAccount operation.
/// </summary>
public sealed record DisassociateFromMasterAccountRequest
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty member account.
    /// </summary>
    public required string DetectorId { get; init; }
}
