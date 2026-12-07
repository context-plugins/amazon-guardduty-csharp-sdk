using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ScanThreatName
{
    /// <summary>
    /// The name of the identified threat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Severity of threat identified as part of the malware scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public string? Severity { get; init; }

    /// <summary>
    /// Total number of files infected with given threat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemCount")]
    public int? ItemCount { get; init; }

    /// <summary>
    /// List of infected files in EBS volume with details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilePaths")]
    public IReadOnlyList<ScanFilePath>? FilePaths { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScanThreatName? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Severity.ValueEquals(other.Severity)
            && ItemCount.ValueEquals(other.ItemCount)
            && FilePaths.ValueEquals(other.FilePaths)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Severity);
        hash.AddValue(ItemCount);
        hash.AddValue(FilePaths);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
