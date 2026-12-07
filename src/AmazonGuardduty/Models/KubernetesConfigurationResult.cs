using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record KubernetesConfigurationResult
{
    [JsonPropertyName("AuditLogs")]
    public required KubernetesAuditLogsConfigurationResult AuditLogs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
