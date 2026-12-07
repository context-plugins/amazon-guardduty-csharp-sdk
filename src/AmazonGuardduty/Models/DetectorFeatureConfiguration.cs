using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DetectorFeatureConfiguration
{
    /// <summary>
    /// The name of the feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameDetectorFeatureConfiguration? Name { get; init; }

    /// <summary>
    /// The status of the feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusVariantOvrfnh? Status { get; init; }

    /// <summary>
    /// Additional configuration for a resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalConfiguration")]
    public IReadOnlyList<DetectorAdditionalConfiguration>? AdditionalConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorFeatureConfiguration? other)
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
