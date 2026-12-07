using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record MemberFeaturesConfigurationAmazonGuardDutyMemberApi
{
    /// <summary>
    /// The name of the feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameMemberFeaturesConfiguration? Name { get; init; }

    /// <summary>
    /// The status of the feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusMemberFeaturesConfiguration? Status { get; init; }

    /// <summary>
    /// Additional configuration of the feature for the member account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalConfiguration")]
    public IReadOnlyList<MemberAdditionalConfigurationAmazonGuardDutyMemberApi>? AdditionalConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemberFeaturesConfigurationAmazonGuardDutyMemberApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && AdditionalConfiguration.ValueEquals(other.AdditionalConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(AdditionalConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
