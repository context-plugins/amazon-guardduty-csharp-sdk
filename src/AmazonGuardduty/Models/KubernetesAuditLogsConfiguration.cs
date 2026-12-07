using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record KubernetesAuditLogsConfiguration
{
    /// <summary>
    /// The status of Kubernetes audit logs as a data source.
    /// </summary>
    [JsonPropertyName("Enable")]
    public required bool Enable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
