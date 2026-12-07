using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the AcceptAdministratorInvitation2 operation.
/// </summary>
public sealed record AcceptAdministratorInvitation2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty member account.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorAdministratorRequest? Body { get; init; }
}
