using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record OrganizationS3LogsConfigurationResult
{
    /// <summary>
    /// A value that describes whether S3 data event logs are automatically enabled for new members of the organization.
    /// </summary>
    [JsonPropertyName("AutoEnable")]
    public required bool AutoEnable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
