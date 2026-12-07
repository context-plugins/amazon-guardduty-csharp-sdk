using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record OrganizationS3LogsConfiguration
{
    /// <summary>
    /// A value that contains information on whether S3 data event logs will be enabled automatically as a data source for the organization.
    /// </summary>
    [JsonPropertyName("AutoEnable")]
    public required bool AutoEnable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
