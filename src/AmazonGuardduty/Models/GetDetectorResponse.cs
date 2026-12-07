using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record GetDetectorResponse
{
    /// <summary>
    /// The timestamp of when the detector was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The publishing frequency of the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingPublishingFrequency")]
    public FindingPublishingFrequency? FindingPublishingFrequency { get; init; }

    /// <summary>
    /// The GuardDuty service role.
    /// </summary>
    [JsonPropertyName("ServiceRole")]
    public required string ServiceRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The detector status.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusGetDetectorResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The last-updated timestamp for the detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public string? UpdatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSources")]
    public DataSourceConfigurationsResult? DataSources { get; init; }

    /// <summary>
    /// The tags of the detector resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Describes the features that have been enabled for the detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Features")]
    public IReadOnlyList<DetectorFeatureConfigurationResult>? Features { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDetectorResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreatedAt.ValueEquals(other.CreatedAt)
            && FindingPublishingFrequency.ValueEquals(other.FindingPublishingFrequency)
            && ServiceRole.ValueEquals(other.ServiceRole)
            && Status.ValueEquals(other.Status)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && DataSources.ValueEquals(other.DataSources)
            && Tags.ValueEquals(other.Tags)
            && Features.ValueEquals(other.Features)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreatedAt);
        hash.AddValue(FindingPublishingFrequency);
        hash.AddValue(ServiceRole);
        hash.AddValue(Status);
        hash.AddValue(UpdatedAt);
        hash.AddValue(DataSources);
        hash.AddValue(Tags);
        hash.AddValue(Features);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
