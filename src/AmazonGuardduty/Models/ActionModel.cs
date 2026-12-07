using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ActionModel
{
    /// <summary>
    /// The GuardDuty finding activity type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionType")]
    public string? ActionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsApiCallAction")]
    public AwsApiCallAction? AwsApiCallAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsRequestAction")]
    public DnsRequestAction? DnsRequestAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkConnectionAction")]
    public NetworkConnectionAction? NetworkConnectionAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortProbeAction")]
    public PortProbeAction? PortProbeAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KubernetesApiCallAction")]
    public KubernetesApiCallAction? KubernetesApiCallAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KubernetesPermissionCheckedDetails")]
    public KubernetesPermissionCheckedDetails? KubernetesPermissionCheckedDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KubernetesRoleBindingDetails")]
    public KubernetesRoleBindingDetails? KubernetesRoleBindingDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KubernetesRoleDetails")]
    public KubernetesRoleDetails? KubernetesRoleDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsLoginAttemptAction")]
    public RdsLoginAttemptAction? RdsLoginAttemptAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
