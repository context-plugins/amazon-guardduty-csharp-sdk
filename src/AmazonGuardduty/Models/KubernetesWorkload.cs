using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record KubernetesWorkload
{
    /// <summary>
    /// A list of unique identifiers for the containers that are part of the Kubernetes workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerUids")]
    public IReadOnlyList<string>? ContainerUids { get; init; }

    /// <summary>
    /// The Kubernetes namespace in which the workload is running, providing logical isolation within the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The types of Kubernetes resources involved in the workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KubernetesResourcesTypes")]
    public KubernetesResourcesTypes? KubernetesResourcesTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KubernetesWorkload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerUids.ValueEquals(other.ContainerUids)
            && Namespace.ValueEquals(other.Namespace)
            && KubernetesResourcesTypes.ValueEquals(other.KubernetesResourcesTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerUids);
        hash.AddValue(Namespace);
        hash.AddValue(KubernetesResourcesTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
