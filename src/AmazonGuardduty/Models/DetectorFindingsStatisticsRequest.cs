using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DetectorFindingsStatisticsRequest
{
    /// <summary>
    /// The types of finding statistics to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingStatisticTypes")]
    public IReadOnlyList<FindingStatisticType>? FindingStatisticTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingCriteria")]
    public FindingCriteria? FindingCriteria { get; init; }

    /// <summary>
    /// Displays the findings statistics grouped by one of the listed valid values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupBy")]
    public GroupBy? GroupBy { get; init; }

    /// <summary>
    /// Displays the sorted findings in the requested order. The default value of orderBy is DESC. You can use this parameter only with the groupBy parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderBy")]
    public OrderByDetectorFindingsStatisticsRequest? OrderBy { get; init; }

    /// <summary>
    /// The maximum number of results to be returned in the response. The default value is 25. You can use this parameter only with the groupBy parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorFindingsStatisticsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingStatisticTypes.ValueEquals(other.FindingStatisticTypes)
            && FindingCriteria.ValueEquals(other.FindingCriteria)
            && GroupBy.ValueEquals(other.GroupBy)
            && OrderBy.ValueEquals(other.OrderBy)
            && MaxResults.ValueEquals(other.MaxResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingStatisticTypes);
        hash.AddValue(FindingCriteria);
        hash.AddValue(GroupBy);
        hash.AddValue(OrderBy);
        hash.AddValue(MaxResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
