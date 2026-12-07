using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DetectorRequestUpdateDetector
{
    /// <summary>
    /// Specifies whether the detector is enabled or not enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enable")]
    public bool? Enable { get; init; }

    /// <summary>
    /// An enum value that specifies how frequently findings are exported, such as to CloudWatch Events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingPublishingFrequency")]
    public FindingPublishingFrequencyDetectorRequestUpdateDetector? FindingPublishingFrequency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSources")]
    public DataSourceConfigurations? DataSources { get; init; }

    /// <summary>
    /// Provides the features that will be updated for the detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Features")]
    public IReadOnlyList<DetectorFeatureConfiguration>? Features { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorRequestUpdateDetector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enable.ValueEquals(other.Enable)
            && FindingPublishingFrequency.ValueEquals(other.FindingPublishingFrequency)
            && DataSources.ValueEquals(other.DataSources)
            && Features.ValueEquals(other.Features)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enable);
        hash.AddValue(FindingPublishingFrequency);
        hash.AddValue(DataSources);
        hash.AddValue(Features);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
