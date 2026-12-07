using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record EcsTask
{
    /// <summary>
    /// The timestamp indicating when the Amazon ECS task was created, in UTC format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The ARN of task definition which describes the container and volume definitions of the Amazon ECS task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskDefinitionArn")]
    public string? TaskDefinitionArn { get; init; }

    /// <summary>
    /// The infrastructure type on which the Amazon ECS task runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchType")]
    public LaunchType? LaunchType { get; init; }

    /// <summary>
    /// A list of unique identifiers for the containers associated with the Amazon ECS task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerUids")]
    public IReadOnlyList<string>? ContainerUids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreatedAt.ValueEquals(other.CreatedAt)
            && TaskDefinitionArn.ValueEquals(other.TaskDefinitionArn)
            && LaunchType.ValueEquals(other.LaunchType)
            && ContainerUids.ValueEquals(other.ContainerUids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreatedAt);
        hash.AddValue(TaskDefinitionArn);
        hash.AddValue(LaunchType);
        hash.AddValue(ContainerUids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
