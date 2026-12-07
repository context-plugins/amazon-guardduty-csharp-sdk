namespace AmazonGuardduty.Requests.MasterApi;

/// <summary>
/// The inputs of the DisassociateFromMasterAccount2 operation.
/// </summary>
public sealed record DisassociateFromMasterAccount2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty member account.
    /// </summary>
    public required string DetectorId { get; init; }
}
