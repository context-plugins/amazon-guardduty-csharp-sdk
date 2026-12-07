using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record FilterCondition
{
    /// <summary>
    /// Represents an equal condition to be applied to a single field when querying for scan entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EqualsValue")]
    public string? EqualsValue { get; init; }

    /// <summary>
    /// Represents a greater than condition to be applied to a single field when querying for scan entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreaterThan")]
    public int? GreaterThan { get; init; }

    /// <summary>
    /// Represents a less than condition to be applied to a single field when querying for scan entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LessThan")]
    public int? LessThan { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
