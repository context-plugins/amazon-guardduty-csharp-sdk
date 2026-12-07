using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record KubernetesRoleBindingDetails
{
    /// <summary>
    /// The kind of the role. For role binding, this value will be RoleBinding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Kind")]
    public string? Kind { get; init; }

    /// <summary>
    /// The name of the RoleBinding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The unique identifier of the role binding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Uid")]
    public string? Uid { get; init; }

    /// <summary>
    /// The name of the role being referenced. This must match the name of the Role or ClusterRole that you want to bind to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleRefName")]
    public string? RoleRefName { get; init; }

    /// <summary>
    /// The type of the role being referenced. This could be either Role or ClusterRole.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleRefKind")]
    public string? RoleRefKind { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
