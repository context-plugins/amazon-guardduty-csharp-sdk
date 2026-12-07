using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record OrganizationKubernetesAuditLogsConfiguration
{
    /// <summary>
    /// A value that contains information on whether Kubernetes audit logs should be enabled automatically as a data source for the organization.
    /// </summary>
    [JsonPropertyName("AutoEnable")]
    public required bool AutoEnable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
