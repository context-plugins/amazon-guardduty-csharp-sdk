using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record OrganizationStatistics
{
    /// <summary>
    /// Total number of accounts in your Amazon Web Services organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalAccountsCount")]
    public int? TotalAccountsCount { get; init; }

    /// <summary>
    /// Total number of accounts in your Amazon Web Services organization that are associated with GuardDuty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberAccountsCount")]
    public int? MemberAccountsCount { get; init; }

    /// <summary>
    /// Total number of active accounts in your Amazon Web Services organization that are associated with GuardDuty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveAccountsCount")]
    public int? ActiveAccountsCount { get; init; }

    /// <summary>
    /// Total number of accounts that have enabled GuardDuty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledAccountsCount")]
    public int? EnabledAccountsCount { get; init; }

    /// <summary>
    /// Retrieves the coverage statistics for each feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountByFeature")]
    public IReadOnlyList<OrganizationFeatureStatistics>? CountByFeature { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrganizationStatistics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TotalAccountsCount.ValueEquals(other.TotalAccountsCount)
            && MemberAccountsCount.ValueEquals(other.MemberAccountsCount)
            && ActiveAccountsCount.ValueEquals(other.ActiveAccountsCount)
            && EnabledAccountsCount.ValueEquals(other.EnabledAccountsCount)
            && CountByFeature.ValueEquals(other.CountByFeature)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TotalAccountsCount);
        hash.AddValue(MemberAccountsCount);
        hash.AddValue(ActiveAccountsCount);
        hash.AddValue(EnabledAccountsCount);
        hash.AddValue(CountByFeature);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
