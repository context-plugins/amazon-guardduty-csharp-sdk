using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DetectorCoverageStatisticsRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterCriteria")]
    public CoverageFilterCriteria? FilterCriteria { get; init; }

    /// <summary>
    /// Represents the statistics type used to aggregate the coverage details.
    /// </summary>
    [JsonPropertyName("StatisticsType")]
    public required IReadOnlyList<StatisticsType> StatisticsType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorCoverageStatisticsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FilterCriteria.ValueEquals(other.FilterCriteria)
            && StatisticsType.ValueEquals(other.StatisticsType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FilterCriteria);
        hash.AddValue(StatisticsType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
