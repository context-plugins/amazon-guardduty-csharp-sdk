using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record KubernetesAuditLogsConfigurationResult
{
    /// <summary>
    /// A value that describes whether Kubernetes audit logs are enabled as a data source.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusKubernetesAuditLogsConfigurationResult Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
