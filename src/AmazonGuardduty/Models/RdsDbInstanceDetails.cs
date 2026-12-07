using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record RdsDbInstanceDetails
{
    /// <summary>
    /// The identifier associated to the database instance that was involved in the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbInstanceIdentifier")]
    public string? DbInstanceIdentifier { get; init; }

    /// <summary>
    /// The database engine of the database instance involved in the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The version of the database engine that was involved in the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The identifier of the database cluster that contains the database instance ID involved in the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the database instance involved in the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbInstanceArn")]
    public string? DbInstanceArn { get; init; }

    /// <summary>
    /// The unique ID of the database resource involved in the activity that prompted GuardDuty to generate the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbiResourceId")]
    public string? DbiResourceId { get; init; }

    /// <summary>
    /// Information about the tag key-value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RdsDbInstanceDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbInstanceIdentifier.ValueEquals(other.DbInstanceIdentifier)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && DbInstanceArn.ValueEquals(other.DbInstanceArn)
            && DbiResourceId.ValueEquals(other.DbiResourceId)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbInstanceIdentifier);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(DbInstanceArn);
        hash.AddValue(DbiResourceId);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
