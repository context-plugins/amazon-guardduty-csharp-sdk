using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record FindingTypeStatistics
{
    /// <summary>
    /// Name of the finding type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingType")]
    public string? FindingType { get; init; }

    /// <summary>
    /// The timestamp at which this finding type was last generated in your environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastGeneratedAt")]
    public DateTimeOffset? LastGeneratedAt { get; init; }

    /// <summary>
    /// The total number of findings associated with generated for each distinct finding type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalFindings")]
    public int? TotalFindings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
