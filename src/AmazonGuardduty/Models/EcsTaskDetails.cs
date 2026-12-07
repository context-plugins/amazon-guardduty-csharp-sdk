using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record EcsTaskDetails
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The ARN of the task definition that creates the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefinitionArn")]
    public string? DefinitionArn { get; init; }

    /// <summary>
    /// The version counter for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskCreatedAt")]
    public DateTimeOffset? TaskCreatedAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// Contains the tag specified when a task is started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartedBy")]
    public string? StartedBy { get; init; }

    /// <summary>
    /// The tags of the ECS Task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The list of data volume definitions for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Volumes")]
    public IReadOnlyList<Volume>? Volumes { get; init; }

    /// <summary>
    /// The containers that's associated with the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Containers")]
    public IReadOnlyList<Container>? Containers { get; init; }

    /// <summary>
    /// The name of the task group that's associated with the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Group")]
    public string? Group { get; init; }

    /// <summary>
    /// A capacity on which the task is running. For example, Fargate and EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchType")]
    public string? LaunchType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsTaskDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && DefinitionArn.ValueEquals(other.DefinitionArn)
            && Version.ValueEquals(other.Version)
            && TaskCreatedAt.ValueEquals(other.TaskCreatedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && StartedBy.ValueEquals(other.StartedBy)
            && Tags.ValueEquals(other.Tags)
            && Volumes.ValueEquals(other.Volumes)
            && Containers.ValueEquals(other.Containers)
            && Group.ValueEquals(other.Group)
            && LaunchType.ValueEquals(other.LaunchType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(DefinitionArn);
        hash.AddValue(Version);
        hash.AddValue(TaskCreatedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(StartedBy);
        hash.AddValue(Tags);
        hash.AddValue(Volumes);
        hash.AddValue(Containers);
        hash.AddValue(Group);
        hash.AddValue(LaunchType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
