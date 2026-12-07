using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record OrganizationKubernetesAuditLogsConfigurationResult
{
    /// <summary>
    /// Whether Kubernetes audit logs data source should be auto-enabled for new members joining the organization.
    /// </summary>
    [JsonPropertyName("AutoEnable")]
    public required bool AutoEnable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
