using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Represents the field name used to sort the coverage details. Replace the enum value CLUSTER_NAME with EKS_CLUSTER_NAME. CLUSTER_NAME has been deprecated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeName>))]
public sealed class AttributeName : OpenStringEnum<AttributeName>
{
    private AttributeName(string value) : base(value)
    {
    }

    public static readonly AttributeName AccountId = new("ACCOUNT_ID");

    public static readonly AttributeName CoverageStatus = new("COVERAGE_STATUS");

    public static readonly AttributeName Issue = new("ISSUE");

    public static readonly AttributeName AddonVersion = new("ADDON_VERSION");

    public static readonly AttributeName UpdatedAt = new("UPDATED_AT");

    public static readonly AttributeName ClusterName = new("CLUSTER_NAME");

    public static readonly AttributeName EksClusterName = new("EKS_CLUSTER_NAME");

    public static readonly AttributeName EcsClusterName = new("ECS_CLUSTER_NAME");

    public static readonly AttributeName InstanceId = new("INSTANCE_ID");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onCoverageStatus,
        Func<TResult> onIssue,
        Func<TResult> onAddonVersion,
        Func<TResult> onUpdatedAt,
        Func<TResult> onClusterName,
        Func<TResult> onEksClusterName,
        Func<TResult> onEcsClusterName,
        Func<TResult> onInstanceId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == CoverageStatus => onCoverageStatus(),
            _ when this == Issue => onIssue(),
            _ when this == AddonVersion => onAddonVersion(),
            _ when this == UpdatedAt => onUpdatedAt(),
            _ when this == ClusterName => onClusterName(),
            _ when this == EksClusterName => onEksClusterName(),
            _ when this == EcsClusterName => onEcsClusterName(),
            _ when this == InstanceId => onInstanceId(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountId,
        Action onCoverageStatus,
        Action onIssue,
        Action onAddonVersion,
        Action onUpdatedAt,
        Action onClusterName,
        Action onEksClusterName,
        Action onEcsClusterName,
        Action onInstanceId,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == CoverageStatus) onCoverageStatus();
        else if (this == Issue) onIssue();
        else if (this == AddonVersion) onAddonVersion();
        else if (this == UpdatedAt) onUpdatedAt();
        else if (this == ClusterName) onClusterName();
        else if (this == EksClusterName) onEksClusterName();
        else if (this == EcsClusterName) onEcsClusterName();
        else if (this == InstanceId) onInstanceId();
        else otherwise(Value);
    }
}
