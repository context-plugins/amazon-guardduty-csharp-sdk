using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ThreatDetectedByName
{
    /// <summary>
    /// Total number of infected files identified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemCount")]
    public int? ItemCount { get; init; }

    /// <summary>
    /// Total number of unique threats by name identified, as part of the malware scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UniqueThreatNameCount")]
    public int? UniqueThreatNameCount { get; init; }

    /// <summary>
    /// Flag to determine if the finding contains every single infected file-path and/or every threat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Shortened")]
    public bool? Shortened { get; init; }

    /// <summary>
    /// List of identified threats with details, organized by threat name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreatNames")]
    public IReadOnlyList<ScanThreatName>? ThreatNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThreatDetectedByName? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ItemCount.ValueEquals(other.ItemCount)
            && UniqueThreatNameCount.ValueEquals(other.UniqueThreatNameCount)
            && Shortened.ValueEquals(other.Shortened)
            && ThreatNames.ValueEquals(other.ThreatNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ItemCount);
        hash.AddValue(UniqueThreatNameCount);
        hash.AddValue(Shortened);
        hash.AddValue(ThreatNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
