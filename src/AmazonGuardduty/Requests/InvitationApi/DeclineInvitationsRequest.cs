using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.InvitationApi;

/// <summary>
/// The inputs of the DeclineInvitations operation.
/// </summary>
public sealed record DeclineInvitationsRequest
{
    public InvitationDeclineRequest? Body { get; init; }
}
