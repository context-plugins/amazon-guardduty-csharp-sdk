using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CoverageFilterCondition
{
    /// <summary>
    /// Represents an equal condition that is applied to a single field while retrieving the coverage details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Equals")]
    public IReadOnlyList<string>? EqualsValue { get; init; }

    /// <summary>
    /// Represents a not equal condition that is applied to a single field while retrieving the coverage details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotEquals")]
    public IReadOnlyList<string>? NotEquals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoverageFilterCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EqualsValue.ValueEquals(other.EqualsValue)
            && NotEquals.ValueEquals(other.NotEquals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EqualsValue);
        hash.AddValue(NotEquals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
