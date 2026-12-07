using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record S3LogsConfigurationResult
{
    /// <summary>
    /// A value that describes whether S3 data event logs are automatically enabled for new members of the organization.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusS3LogsConfigurationResult Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
