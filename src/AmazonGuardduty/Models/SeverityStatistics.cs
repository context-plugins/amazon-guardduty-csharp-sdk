using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record SeverityStatistics
{
    /// <summary>
    /// The timestamp at which a finding type for a specific severity was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastGeneratedAt")]
    public DateTimeOffset? LastGeneratedAt { get; init; }

    /// <summary>
    /// The severity level associated with each finding type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public double? Severity { get; init; }

    /// <summary>
    /// The total number of findings associated with this severity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalFindings")]
    public int? TotalFindings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
