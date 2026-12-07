using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CoverageStatistics
{
    /// <summary>
    /// Represents coverage statistics for EKS clusters aggregated by resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountByResourceType")]
    public IReadOnlyDictionary<string, int>? CountByResourceType
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Represents coverage statistics for EKS clusters aggregated by coverage status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountByCoverageStatus")]
    public IReadOnlyDictionary<string, int>? CountByCoverageStatus
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoverageStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CountByResourceType.ValueEquals(other.CountByResourceType)
            && CountByCoverageStatus.ValueEquals(other.CountByCoverageStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CountByResourceType);
        hash.AddValue(CountByCoverageStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
