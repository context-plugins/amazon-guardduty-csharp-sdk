using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Admin;

/// <summary>
/// The inputs of the DisableOrganizationAdminAccount operation.
/// </summary>
public sealed record DisableOrganizationAdminAccountRequest
{
    public AdminDisableRequest? Body { get; init; }
}
