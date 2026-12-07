using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record DataSourceConfigurationsResult
{
    [JsonPropertyName("CloudTrail")]
    public required CloudTrailConfigurationResult CloudTrail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DNSLogs")]
    public required DnsLogsConfigurationResult DnsLogs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("FlowLogs")]
    public required FlowLogsConfigurationResult FlowLogs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("S3Logs")]
    public required S3LogsConfigurationResult S3Logs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Kubernetes")]
    public KubernetesConfigurationResult? Kubernetes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MalwareProtection")]
    public MalwareProtectionConfigurationResult? MalwareProtection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
