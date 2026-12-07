using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record UsageStatistics
{
    /// <summary>
    /// The usage statistic sum organized by account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SumByAccount")]
    public IReadOnlyList<UsageAccountResult>? SumByAccount { get; init; }

    /// <summary>
    /// Lists the top 50 accounts by feature that have generated the most GuardDuty usage, in the order from most to least expensive. Currently, this doesn't support RDS_LOGIN_EVENTS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopAccountsByFeature")]
    public IReadOnlyList<UsageTopAccountsResult>? TopAccountsByFeature { get; init; }

    /// <summary>
    /// The usage statistic sum organized by on data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SumByDataSource")]
    public IReadOnlyList<UsageDataSourceResult>? SumByDataSource { get; init; }

    /// <summary>
    /// The usage statistic sum organized by resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SumByResource")]
    public IReadOnlyList<UsageResourceResult>? SumByResource { get; init; }

    /// <summary>
    /// Lists the top 50 resources that have generated the most GuardDuty usage, in order from most to least expensive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopResources")]
    public IReadOnlyList<UsageResourceResult>? TopResources { get; init; }

    /// <summary>
    /// The usage statistic sum organized by feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SumByFeature")]
    public IReadOnlyList<UsageFeatureResult>? SumByFeature { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UsageStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SumByAccount.ValueEquals(other.SumByAccount)
            && TopAccountsByFeature.ValueEquals(other.TopAccountsByFeature)
            && SumByDataSource.ValueEquals(other.SumByDataSource)
            && SumByResource.ValueEquals(other.SumByResource)
            && TopResources.ValueEquals(other.TopResources)
            && SumByFeature.ValueEquals(other.SumByFeature)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SumByAccount);
        hash.AddValue(TopAccountsByFeature);
        hash.AddValue(SumByDataSource);
        hash.AddValue(SumByResource);
        hash.AddValue(TopResources);
        hash.AddValue(SumByFeature);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
