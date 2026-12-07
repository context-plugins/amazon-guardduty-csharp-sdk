using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record RdsLimitlessDbDetails
{
    /// <summary>
    /// The name associated with the Limitless DB shard group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbShardGroupIdentifier")]
    public string? DbShardGroupIdentifier { get; init; }

    /// <summary>
    /// The resource identifier of the DB shard group within the Limitless Database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbShardGroupResourceId")]
    public string? DbShardGroupResourceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the DB shard group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbShardGroupArn")]
    public string? DbShardGroupArn { get; init; }

    /// <summary>
    /// The database engine of the database instance involved in the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The version of the database engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The name of the database cluster that is a part of the Limitless Database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// Information about the tag key-value pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RdsLimitlessDbDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbShardGroupIdentifier.ValueEquals(other.DbShardGroupIdentifier)
            && DbShardGroupResourceId.ValueEquals(other.DbShardGroupResourceId)
            && DbShardGroupArn.ValueEquals(other.DbShardGroupArn)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbShardGroupIdentifier);
        hash.AddValue(DbShardGroupResourceId);
        hash.AddValue(DbShardGroupArn);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
