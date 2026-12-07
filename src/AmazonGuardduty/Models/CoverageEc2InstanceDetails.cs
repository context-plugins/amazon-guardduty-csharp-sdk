using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record CoverageEc2InstanceDetails
{
    /// <summary>
    /// The Amazon EC2 instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The instance type of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The cluster ARN of the Amazon ECS cluster running on the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentDetails")]
    public AgentDetails? AgentDetails { get; init; }

    /// <summary>
    /// Indicates how the GuardDuty security agent is managed for this resource. AUTO_MANAGED indicates that GuardDuty deploys and manages updates for this resource. MANUAL indicates that you are responsible to deploy, update, and manage the GuardDuty security agent updates for this resource. The DISABLED status doesn't apply to Amazon EC2 instances and Amazon EKS clusters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagementType")]
    public ManagementType? ManagementType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
