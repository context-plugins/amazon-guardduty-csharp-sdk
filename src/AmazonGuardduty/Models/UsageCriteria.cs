using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record UsageCriteria
{
    /// <summary>
    /// The account IDs to aggregate usage statistics from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountIds")]
    public IReadOnlyList<string>? AccountIds { get; init; }

    /// <summary>
    /// The data sources to aggregate usage statistics from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSources")]
    public IReadOnlyList<DataSourceUsageCriteria>? DataSources { get; init; }

    /// <summary>
    /// The resources to aggregate usage statistics from. Only accepts exact resource names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<string>? Resources { get; init; }

    /// <summary>
    /// The features to aggregate usage statistics from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Features")]
    public IReadOnlyList<FeatureUsageCriteria>? Features { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UsageCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIds.ValueEquals(other.AccountIds)
            && DataSources.ValueEquals(other.DataSources)
            && Resources.ValueEquals(other.Resources)
            && Features.ValueEquals(other.Features)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIds);
        hash.AddValue(DataSources);
        hash.AddValue(Resources);
        hash.AddValue(Features);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
