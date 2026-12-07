using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The types of Kubernetes resources involved in the workload.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KubernetesResourcesTypes>))]
public sealed class KubernetesResourcesTypes : OpenStringEnum<KubernetesResourcesTypes>
{
    private KubernetesResourcesTypes(string value) : base(value)
    {
    }

    public static readonly KubernetesResourcesTypes Pods = new("PODS");

    public static readonly KubernetesResourcesTypes Jobs = new("JOBS");

    public static readonly KubernetesResourcesTypes Cronjobs = new("CRONJOBS");

    public static readonly KubernetesResourcesTypes Deployments = new("DEPLOYMENTS");

    public static readonly KubernetesResourcesTypes Daemonsets = new("DAEMONSETS");

    public static readonly KubernetesResourcesTypes Statefulsets = new("STATEFULSETS");

    public static readonly KubernetesResourcesTypes Replicasets = new("REPLICASETS");

    public static readonly KubernetesResourcesTypes Replicationcontrollers = new("REPLICATIONCONTROLLERS");

    public TResult Match<TResult>(Func<TResult> onPods,
        Func<TResult> onJobs,
        Func<TResult> onCronjobs,
        Func<TResult> onDeployments,
        Func<TResult> onDaemonsets,
        Func<TResult> onStatefulsets,
        Func<TResult> onReplicasets,
        Func<TResult> onReplicationcontrollers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pods => onPods(),
            _ when this == Jobs => onJobs(),
            _ when this == Cronjobs => onCronjobs(),
            _ when this == Deployments => onDeployments(),
            _ when this == Daemonsets => onDaemonsets(),
            _ when this == Statefulsets => onStatefulsets(),
            _ when this == Replicasets => onReplicasets(),
            _ when this == Replicationcontrollers => onReplicationcontrollers(),
            _ => otherwise(Value)
        };

    public void Match(Action onPods,
        Action onJobs,
        Action onCronjobs,
        Action onDeployments,
        Action onDaemonsets,
        Action onStatefulsets,
        Action onReplicasets,
        Action onReplicationcontrollers,
        Action<string> otherwise)
    {
        if (this == Pods) onPods();
        else if (this == Jobs) onJobs();
        else if (this == Cronjobs) onCronjobs();
        else if (this == Deployments) onDeployments();
        else if (this == Daemonsets) onDaemonsets();
        else if (this == Statefulsets) onStatefulsets();
        else if (this == Replicasets) onReplicasets();
        else if (this == Replicationcontrollers) onReplicationcontrollers();
        else otherwise(Value);
    }
}
