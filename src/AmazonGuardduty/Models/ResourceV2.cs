using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record ResourceV2
{
    /// <summary>
    /// The unique identifier of the resource.
    /// </summary>
    [JsonPropertyName("Uid")]
    public required string Uid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID to which the resource belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The type of the Amazon Web Services resource.
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required ResourceTypeResourceV2 ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Region where the resource belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Region")]
    public string? Region { get; init; }

    /// <summary>
    /// The Amazon Web Services service of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Service")]
    public string? Service { get; init; }

    /// <summary>
    /// The cloud partition within the Amazon Web Services Region to which the resource belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudPartition")]
    public string? CloudPartition { get; init; }

    /// <summary>
    /// Contains information about the tags associated with the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Data")]
    public ResourceData? Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceV2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uid.ValueEquals(other.Uid)
            && Name.ValueEquals(other.Name)
            && AccountId.ValueEquals(other.AccountId)
            && ResourceType.ValueEquals(other.ResourceType)
            && Region.ValueEquals(other.Region)
            && Service.ValueEquals(other.Service)
            && CloudPartition.ValueEquals(other.CloudPartition)
            && Tags.ValueEquals(other.Tags)
            && Data.ValueEquals(other.Data)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uid);
        hash.AddValue(Name);
        hash.AddValue(AccountId);
        hash.AddValue(ResourceType);
        hash.AddValue(Region);
        hash.AddValue(Service);
        hash.AddValue(CloudPartition);
        hash.AddValue(Tags);
        hash.AddValue(Data);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
