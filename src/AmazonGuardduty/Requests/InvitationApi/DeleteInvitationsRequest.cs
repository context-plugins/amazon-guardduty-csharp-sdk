using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.InvitationApi;

/// <summary>
/// The inputs of the DeleteInvitations operation.
/// </summary>
public sealed record DeleteInvitationsRequest
{
    public InvitationDeleteRequest? Body { get; init; }
}
