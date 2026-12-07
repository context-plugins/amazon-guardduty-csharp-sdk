using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record OrganizationKubernetesConfigurationResult
{
    [JsonPropertyName("AuditLogs")]
    public required OrganizationKubernetesAuditLogsConfigurationResult AuditLogs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
