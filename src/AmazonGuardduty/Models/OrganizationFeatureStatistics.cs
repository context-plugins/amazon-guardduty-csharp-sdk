using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record OrganizationFeatureStatistics
{
    /// <summary>
    /// Name of the feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameOrganizationFeatureStatistics? Name { get; init; }

    /// <summary>
    /// Total number of accounts that have enabled a specific feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledAccountsCount")]
    public int? EnabledAccountsCount { get; init; }

    /// <summary>
    /// Name of the additional configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalConfiguration")]
    public IReadOnlyList<OrganizationFeatureStatisticsAdditionalConfiguration>? AdditionalConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrganizationFeatureStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && EnabledAccountsCount.ValueEquals(other.EnabledAccountsCount)
            && AdditionalConfiguration.ValueEquals(other.AdditionalConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(EnabledAccountsCount);
        hash.AddValue(AdditionalConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
