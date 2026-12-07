using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record FindingStatistics
{
    /// <summary>
    /// Represents a list of map of severity to count statistics for a set of findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountBySeverity")]
    public IReadOnlyDictionary<string, int>? CountBySeverity
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Represents a list of map of accounts with a findings count associated with each account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupedByAccount")]
    public IReadOnlyList<AccountStatistics>? GroupedByAccount { get; init; }

    /// <summary>
    /// Represents a list of map of dates with a count of total findings generated on each date per severity level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupedByDate")]
    public IReadOnlyList<DateStatistics>? GroupedByDate { get; init; }

    /// <summary>
    /// Represents a list of map of finding types with a count of total findings generated for each type. Based on the orderBy parameter, this request returns either the most occurring finding types or the least occurring finding types. If the orderBy parameter is ASC, this will represent the least occurring finding types in your account; otherwise, this will represent the most occurring finding types. The default value of orderBy is DESC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupedByFindingType")]
    public IReadOnlyList<FindingTypeStatistics>? GroupedByFindingType { get; init; }

    /// <summary>
    /// Represents a list of map of top resources with a count of total findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupedByResource")]
    public IReadOnlyList<ResourceStatistics>? GroupedByResource { get; init; }

    /// <summary>
    /// Represents a list of map of total findings for each severity level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupedBySeverity")]
    public IReadOnlyList<SeverityStatistics>? GroupedBySeverity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FindingStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CountBySeverity.ValueEquals(other.CountBySeverity)
            && GroupedByAccount.ValueEquals(other.GroupedByAccount)
            && GroupedByDate.ValueEquals(other.GroupedByDate)
            && GroupedByFindingType.ValueEquals(other.GroupedByFindingType)
            && GroupedByResource.ValueEquals(other.GroupedByResource)
            && GroupedBySeverity.ValueEquals(other.GroupedBySeverity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CountBySeverity);
        hash.AddValue(GroupedByAccount);
        hash.AddValue(GroupedByDate);
        hash.AddValue(GroupedByFindingType);
        hash.AddValue(GroupedByResource);
        hash.AddValue(GroupedBySeverity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
