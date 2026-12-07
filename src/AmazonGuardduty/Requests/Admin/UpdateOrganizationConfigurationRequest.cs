using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Admin;

/// <summary>
/// The inputs of the UpdateOrganizationConfiguration operation.
/// </summary>
public sealed record UpdateOrganizationConfigurationRequest
{
    /// <summary>
    /// The ID of the detector that configures the delegated administrator. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorAdminRequest? Body { get; init; }
}
