using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record EbsVolumeScanDetails
{
    /// <summary>
    /// Unique Id of the malware scan that generated the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanId")]
    public string? ScanId { get; init; }

    /// <summary>
    /// Returns the start date and time of the malware scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanStartedAt")]
    public DateTimeOffset? ScanStartedAt { get; init; }

    /// <summary>
    /// Returns the completion date and time of the malware scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanCompletedAt")]
    public DateTimeOffset? ScanCompletedAt { get; init; }

    /// <summary>
    /// GuardDuty finding ID that triggered a malware scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TriggerFindingId")]
    public string? TriggerFindingId { get; init; }

    /// <summary>
    /// Contains list of threat intelligence sources used to detect threats.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sources")]
    public IReadOnlyList<string>? Sources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanDetections")]
    public ScanDetections? ScanDetections { get; init; }

    /// <summary>
    /// Specifies the scan type that invoked the malware scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanType")]
    public ScanType? ScanType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EbsVolumeScanDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanId.ValueEquals(other.ScanId)
            && ScanStartedAt.ValueEquals(other.ScanStartedAt)
            && ScanCompletedAt.ValueEquals(other.ScanCompletedAt)
            && TriggerFindingId.ValueEquals(other.TriggerFindingId)
            && Sources.ValueEquals(other.Sources)
            && ScanDetections.ValueEquals(other.ScanDetections)
            && ScanType.ValueEquals(other.ScanType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanId);
        hash.AddValue(ScanStartedAt);
        hash.AddValue(ScanCompletedAt);
        hash.AddValue(TriggerFindingId);
        hash.AddValue(Sources);
        hash.AddValue(ScanDetections);
        hash.AddValue(ScanType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
