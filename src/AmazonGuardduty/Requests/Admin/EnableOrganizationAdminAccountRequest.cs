using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Admin;

/// <summary>
/// The inputs of the EnableOrganizationAdminAccount operation.
/// </summary>
public sealed record EnableOrganizationAdminAccountRequest
{
    public AdminEnableRequest? Body { get; init; }
}
