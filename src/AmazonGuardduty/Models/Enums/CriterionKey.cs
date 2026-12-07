using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// An enum value representing possible filter fields. Replace the enum value CLUSTER_NAME with EKS_CLUSTER_NAME. CLUSTER_NAME has been deprecated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CriterionKey>))]
public sealed class CriterionKey : OpenStringEnum<CriterionKey>
{
    private CriterionKey(string value) : base(value)
    {
    }

    public static readonly CriterionKey AccountId = new("ACCOUNT_ID");

    public static readonly CriterionKey ResourceType = new("RESOURCE_TYPE");

    public static readonly CriterionKey CoverageStatus = new("COVERAGE_STATUS");

    public static readonly CriterionKey AddonVersion = new("ADDON_VERSION");

    public static readonly CriterionKey ClusterName = new("CLUSTER_NAME");

    public static readonly CriterionKey EcsClusterName = new("ECS_CLUSTER_NAME");

    public static readonly CriterionKey ManagementType = new("MANAGEMENT_TYPE");

    public static readonly CriterionKey EksClusterName = new("EKS_CLUSTER_NAME");

    public static readonly CriterionKey AgentVersion = new("AGENT_VERSION");

    public static readonly CriterionKey InstanceId = new("INSTANCE_ID");

    public static readonly CriterionKey ClusterArn = new("CLUSTER_ARN");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onResourceType,
        Func<TResult> onCoverageStatus,
        Func<TResult> onAddonVersion,
        Func<TResult> onClusterName,
        Func<TResult> onEcsClusterName,
        Func<TResult> onManagementType,
        Func<TResult> onEksClusterName,
        Func<TResult> onAgentVersion,
        Func<TResult> onInstanceId,
        Func<TResult> onClusterArn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == ResourceType => onResourceType(),
            _ when this == CoverageStatus => onCoverageStatus(),
            _ when this == AddonVersion => onAddonVersion(),
            _ when this == ClusterName => onClusterName(),
            _ when this == EcsClusterName => onEcsClusterName(),
            _ when this == ManagementType => onManagementType(),
            _ when this == EksClusterName => onEksClusterName(),
            _ when this == AgentVersion => onAgentVersion(),
            _ when this == InstanceId => onInstanceId(),
            _ when this == ClusterArn => onClusterArn(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountId,
        Action onResourceType,
        Action onCoverageStatus,
        Action onAddonVersion,
        Action onClusterName,
        Action onEcsClusterName,
        Action onManagementType,
        Action onEksClusterName,
        Action onAgentVersion,
        Action onInstanceId,
        Action onClusterArn,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == ResourceType) onResourceType();
        else if (this == CoverageStatus) onCoverageStatus();
        else if (this == AddonVersion) onAddonVersion();
        else if (this == ClusterName) onClusterName();
        else if (this == EcsClusterName) onEcsClusterName();
        else if (this == ManagementType) onManagementType();
        else if (this == EksClusterName) onEksClusterName();
        else if (this == AgentVersion) onAgentVersion();
        else if (this == InstanceId) onInstanceId();
        else if (this == ClusterArn) onClusterArn();
        else otherwise(Value);
    }
}
