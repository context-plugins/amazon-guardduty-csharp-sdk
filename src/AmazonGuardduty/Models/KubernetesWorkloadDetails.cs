using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record KubernetesWorkloadDetails
{
    /// <summary>
    /// Kubernetes workload name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Kubernetes workload type (e.g. Pod, Deployment, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// Kubernetes workload ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Uid")]
    public string? Uid { get; init; }

    /// <summary>
    /// Kubernetes namespace that the workload is part of.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// Whether the hostNetwork flag is enabled for the pods included in the workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostNetwork")]
    public bool? HostNetwork { get; init; }

    /// <summary>
    /// The service account name that is associated with a Kubernetes workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceAccountName")]
    public string? ServiceAccountName { get; init; }

    /// <summary>
    /// Containers running as part of the Kubernetes workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Containers")]
    public IReadOnlyList<Container>? Containers { get; init; }

    /// <summary>
    /// Volumes used by the Kubernetes workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Volumes")]
    public IReadOnlyList<Volume>? Volumes { get; init; }

    /// <summary>
    /// Whether the host IPC flag is enabled for the pods in the workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostIPC")]
    public bool? HostIpc { get; init; }

    /// <summary>
    /// Whether the host PID flag is enabled for the pods in the workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostPID")]
    public bool? HostPid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KubernetesWorkloadDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Uid.ValueEquals(other.Uid)
            && Namespace.ValueEquals(other.Namespace)
            && HostNetwork.ValueEquals(other.HostNetwork)
            && ServiceAccountName.ValueEquals(other.ServiceAccountName)
            && Containers.ValueEquals(other.Containers)
            && Volumes.ValueEquals(other.Volumes)
            && HostIpc.ValueEquals(other.HostIpc)
            && HostPid.ValueEquals(other.HostPid)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(Uid);
        hash.AddValue(Namespace);
        hash.AddValue(HostNetwork);
        hash.AddValue(ServiceAccountName);
        hash.AddValue(Containers);
        hash.AddValue(Volumes);
        hash.AddValue(HostIpc);
        hash.AddValue(HostPid);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
