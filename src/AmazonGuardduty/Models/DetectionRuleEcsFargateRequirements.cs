using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record DetectionRuleEcsFargateRequirements
{
    /// <summary>
    /// The minimum GuardDuty agent version required to run the rule on Amazon ECS with the Fargate launch type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinAgentVersion")]
    public string? MinAgentVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
