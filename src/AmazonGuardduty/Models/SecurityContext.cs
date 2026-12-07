using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record SecurityContext
{
    /// <summary>
    /// Whether the container is privileged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Privileged")]
    public bool? Privileged { get; init; }

    /// <summary>
    /// Whether or not a container or a Kubernetes pod is allowed to gain more privileges than its parent process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowPrivilegeEscalation")]
    public bool? AllowPrivilegeEscalation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
