using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record OrganizationDataSourceConfigurationsResult
{
    [JsonPropertyName("S3Logs")]
    public required OrganizationS3LogsConfigurationResult S3Logs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Kubernetes")]
    public OrganizationKubernetesConfigurationResult? Kubernetes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MalwareProtection")]
    public OrganizationMalwareProtectionConfigurationResult? MalwareProtection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
