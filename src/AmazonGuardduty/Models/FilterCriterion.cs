using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record FilterCriterion
{
    /// <summary>
    /// An enum value representing possible scan properties to match with given scan entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CriterionKey")]
    public CriterionKeyFilterCriterion? CriterionKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterCondition")]
    public FilterCondition? FilterCondition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
