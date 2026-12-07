using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record CloudTrailConfigurationResult
{
    /// <summary>
    /// Describes whether CloudTrail is enabled as a data source for the detector.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonGuardDutyDetectorApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
