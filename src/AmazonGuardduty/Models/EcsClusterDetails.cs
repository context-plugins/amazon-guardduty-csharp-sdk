using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record EcsClusterDetails
{
    /// <summary>
    /// The name of the ECS Cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The status of the ECS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The number of services that are running on the cluster in an ACTIVE state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveServicesCount")]
    public int? ActiveServicesCount { get; init; }

    /// <summary>
    /// The number of container instances registered into the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegisteredContainerInstancesCount")]
    public int? RegisteredContainerInstancesCount { get; init; }

    /// <summary>
    /// The number of tasks in the cluster that are in the RUNNING state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunningTasksCount")]
    public int? RunningTasksCount { get; init; }

    /// <summary>
    /// The tags of the ECS Cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskDetails")]
    public EcsTaskDetails? TaskDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsClusterDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && Status.ValueEquals(other.Status)
            && ActiveServicesCount.ValueEquals(other.ActiveServicesCount)
            && RegisteredContainerInstancesCount.ValueEquals(other.RegisteredContainerInstancesCount)
            && RunningTasksCount.ValueEquals(other.RunningTasksCount)
            && Tags.ValueEquals(other.Tags)
            && TaskDetails.ValueEquals(other.TaskDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(Status);
        hash.AddValue(ActiveServicesCount);
        hash.AddValue(RegisteredContainerInstancesCount);
        hash.AddValue(RunningTasksCount);
        hash.AddValue(Tags);
        hash.AddValue(TaskDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
