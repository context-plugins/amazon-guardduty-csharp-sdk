using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ScanResourceCriteria
{
    /// <summary>
    /// Represents condition that when matched will allow a malware scan for a certain resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Include")]
    public IReadOnlyDictionary<string, ScanCondition>? Include
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Represents condition that when matched will prevent a malware scan for a certain resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Exclude")]
    public IReadOnlyDictionary<string, ScanCondition>? Exclude
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScanResourceCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Include.ValueEquals(other.Include)
            && Exclude.ValueEquals(other.Exclude)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Include);
        hash.AddValue(Exclude);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
