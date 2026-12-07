using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ContainerInstanceDetails
{
    /// <summary>
    /// Represents the nodes in the Amazon ECS cluster that has a HEALTHY coverage status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoveredContainerInstances")]
    public int? CoveredContainerInstances { get; init; }

    /// <summary>
    /// Represents total number of nodes in the Amazon ECS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompatibleContainerInstances")]
    public int? CompatibleContainerInstances { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
