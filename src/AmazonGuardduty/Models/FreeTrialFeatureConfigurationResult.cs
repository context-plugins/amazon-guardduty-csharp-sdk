using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record FreeTrialFeatureConfigurationResult
{
    /// <summary>
    /// The name of the feature for which the free trial is configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameAmazonGuardDutyDetectorApi? Name { get; init; }

    /// <summary>
    /// The number of the remaining free trial days for the feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FreeTrialDaysRemaining")]
    public int? FreeTrialDaysRemaining { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
