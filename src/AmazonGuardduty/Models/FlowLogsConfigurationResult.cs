using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record FlowLogsConfigurationResult
{
    /// <summary>
    /// Denotes whether VPC flow logs is enabled as a data source.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusFlowLogsConfigurationResult Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
