using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.MemberApi;

/// <summary>
/// The inputs of the DisassociateMembers2 operation.
/// </summary>
public sealed record DisassociateMembers2Request
{
    /// <summary>
    /// The unique ID of the detector of the GuardDuty account whose members you want to disassociate from the administrator account.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorMemberDisassociateRequest? Body { get; init; }
}
