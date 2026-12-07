using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record EbsVolumeDetails
{
    /// <summary>
    /// List of EBS volumes that were scanned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScannedVolumeDetails")]
    public IReadOnlyList<VolumeDetail>? ScannedVolumeDetails { get; init; }

    /// <summary>
    /// List of EBS volumes that were skipped from the malware scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SkippedVolumeDetails")]
    public IReadOnlyList<VolumeDetail>? SkippedVolumeDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EbsVolumeDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScannedVolumeDetails.ValueEquals(other.ScannedVolumeDetails)
            && SkippedVolumeDetails.ValueEquals(other.SkippedVolumeDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScannedVolumeDetails);
        hash.AddValue(SkippedVolumeDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
