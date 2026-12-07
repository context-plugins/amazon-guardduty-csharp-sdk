using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DescribeOrganizationConfigurationResponse
{
    /// <summary>
    /// Indicates whether GuardDuty is automatically enabled for accounts added to the organization. Even though this is still supported, we recommend using AutoEnableOrganizationMembers to achieve the similar results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEnable")]
    public bool? AutoEnable { get; init; }

    /// <summary>
    /// Indicates whether the maximum number of allowed member accounts are already associated with the delegated administrator account for your organization.
    /// </summary>
    [JsonPropertyName("MemberAccountLimitReached")]
    public required bool MemberAccountLimitReached { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSources")]
    public OrganizationDataSourceConfigurationsResult? DataSources { get; init; }

    /// <summary>
    /// A list of features that are configured for this organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Features")]
    public IReadOnlyList<OrganizationFeatureConfigurationResult>? Features { get; init; }

    /// <summary>
    /// The pagination parameter to be used on the next list operation to retrieve more items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Indicates the auto-enablement configuration of GuardDuty or any of the corresponding protection plans for the member accounts in the organization. NEW: Indicates that when a new account joins the organization, they will have GuardDuty or any of the corresponding protection plans enabled automatically. ALL: Indicates that all accounts in the organization have GuardDuty and any of the corresponding protection plans enabled automatically. This includes NEW accounts that join the organization and accounts that may have been suspended or removed from the organization in GuardDuty. NONE: Indicates t
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoEnableOrganizationMembers")]
    public AutoEnableOrganizationMembers? AutoEnableOrganizationMembers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeOrganizationConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoEnable.ValueEquals(other.AutoEnable)
            && MemberAccountLimitReached.ValueEquals(other.MemberAccountLimitReached)
            && DataSources.ValueEquals(other.DataSources)
            && Features.ValueEquals(other.Features)
            && NextToken.ValueEquals(other.NextToken)
            && AutoEnableOrganizationMembers.ValueEquals(other.AutoEnableOrganizationMembers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoEnable);
        hash.AddValue(MemberAccountLimitReached);
        hash.AddValue(DataSources);
        hash.AddValue(Features);
        hash.AddValue(NextToken);
        hash.AddValue(AutoEnableOrganizationMembers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
