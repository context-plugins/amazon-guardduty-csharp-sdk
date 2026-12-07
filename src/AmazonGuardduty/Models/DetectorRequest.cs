using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DetectorRequest
{
    /// <summary>
    /// A Boolean value that specifies whether the detector is to be enabled.
    /// </summary>
    [JsonPropertyName("Enable")]
    public required bool Enable { get; init; }

    /// <summary>
    /// The idempotency token for the create request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// A value that specifies how frequently updated findings are exported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FindingPublishingFrequency")]
    public FindingPublishingFrequencyDetectorRequest? FindingPublishingFrequency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSources")]
    public DataSourceConfigurations? DataSources { get; init; }

    /// <summary>
    /// The tags to be added to a new detector resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of features that will be configured for the detector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Features")]
    public IReadOnlyList<DetectorFeatureConfiguration>? Features { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enable.ValueEquals(other.Enable)
            && ClientToken.ValueEquals(other.ClientToken)
            && FindingPublishingFrequency.ValueEquals(other.FindingPublishingFrequency)
            && DataSources.ValueEquals(other.DataSources)
            && Tags.ValueEquals(other.Tags)
            && Features.ValueEquals(other.Features)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enable);
        hash.AddValue(ClientToken);
        hash.AddValue(FindingPublishingFrequency);
        hash.AddValue(DataSources);
        hash.AddValue(Tags);
        hash.AddValue(Features);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
