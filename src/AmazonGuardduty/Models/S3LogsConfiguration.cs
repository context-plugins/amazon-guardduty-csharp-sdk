using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record S3LogsConfiguration
{
    /// <summary>
    /// The status of S3 data event logs as a data source.
    /// </summary>
    [JsonPropertyName("Enable")]
    public required bool Enable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
