using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DnsLogsConfigurationResult
{
    /// <summary>
    /// Denotes whether DNS logs is enabled as a data source.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusDnsLogsConfigurationResult Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
