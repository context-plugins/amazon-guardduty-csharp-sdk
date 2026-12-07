using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ScanCondition
{
    /// <summary>
    /// Represents an mapEqual condition to be applied to a single field when triggering for malware scan.
    /// </summary>
    [JsonPropertyName("MapEquals")]
    public required IReadOnlyList<ScanConditionPair> MapEquals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScanCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MapEquals.ValueEquals(other.MapEquals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MapEquals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
