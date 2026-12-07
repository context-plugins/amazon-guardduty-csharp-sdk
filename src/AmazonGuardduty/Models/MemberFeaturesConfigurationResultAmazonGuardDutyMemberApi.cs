using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record MemberFeaturesConfigurationResultAmazonGuardDutyMemberApi
{
    /// <summary>
    /// Indicates the name of the feature that is enabled for the detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameMemberFeaturesConfigurationResult? Name { get; init; }

    /// <summary>
    /// Indicates the status of the feature that is enabled for the detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusMemberFeaturesConfigurationResult? Status { get; init; }

    /// <summary>
    /// The timestamp at which the feature object was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// Indicates the additional configuration of the feature that is configured for the member account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalConfiguration")]
    public IReadOnlyList<MemberAdditionalConfigurationResult>? AdditionalConfiguration { get; init; }

    /// <summary>
    /// Indicates what manages the feature. A value of GUARDDUTY_POLICY means a GuardDuty policy manages the feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedBy")]
    public ManagedByMemberFeaturesConfigurationResult? ManagedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemberFeaturesConfigurationResultAmazonGuardDutyMemberApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalConfiguration.ValueEquals(other.AdditionalConfiguration)
            && ManagedBy.ValueEquals(other.ManagedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalConfiguration);
        hash.AddValue(ManagedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
