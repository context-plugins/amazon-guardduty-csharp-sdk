using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.AdministratorApi;

/// <summary>
/// The inputs of the AcceptAdministratorInvitation operation.
/// </summary>
public sealed record AcceptAdministratorInvitationRequest
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty member account.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorAdministratorRequest? Body { get; init; }
}
