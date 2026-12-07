using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Threat
{
    /// <summary>
    /// Name of the detected threat that caused GuardDuty to generate this finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Source of the threat that generated this finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    /// <summary>
    /// Information about the nested item path and hash of the protected resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemPaths")]
    public IReadOnlyList<ItemPath>? ItemPaths { get; init; }

    /// <summary>
    /// The number of occurrences of this specific threat detected during the scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// The hash identifier of the detected malware threat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hash")]
    public string? Hash { get; init; }

    /// <summary>
    /// Detailed information about the detected malware threat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemDetails")]
    public IReadOnlyList<ItemDetails>? ItemDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Threat? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Source.ValueEquals(other.Source)
            && ItemPaths.ValueEquals(other.ItemPaths)
            && Count.ValueEquals(other.Count)
            && Hash.ValueEquals(other.Hash)
            && ItemDetails.ValueEquals(other.ItemDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Source);
        hash.AddValue(ItemPaths);
        hash.AddValue(Count);
        hash.AddValue(Hash);
        hash.AddValue(ItemDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
