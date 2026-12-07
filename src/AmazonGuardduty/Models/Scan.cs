using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record Scan
{
    /// <summary>
    /// The unique ID of the detector that is associated with the request. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetectorId")]
    public string? DetectorId { get; init; }

    /// <summary>
    /// The unique detector ID of the administrator account that the request is associated with. If the account is an administrator, the AdminDetectorId will be the same as the one used for DetectorId. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdminDetectorId")]
    public string? AdminDetectorId { get; init; }

    /// <summary>
    /// The unique scan ID associated with a scan entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanId")]
    public string? ScanId { get; init; }

    /// <summary>
    /// An enum value representing possible scan statuses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanStatus")]
    public ScanStatus? ScanStatus { get; init; }

    /// <summary>
    /// Represents the reason for FAILED scan status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The timestamp of when the scan was triggered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanStartTime")]
    public DateTimeOffset? ScanStartTime { get; init; }

    /// <summary>
    /// The timestamp of when the scan was finished.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanEndTime")]
    public DateTimeOffset? ScanEndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TriggerDetails")]
    public TriggerDetails? TriggerDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceDetails")]
    public ResourceDetails? ResourceDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanResultDetails")]
    public ScanResultDetails? ScanResultDetails { get; init; }

    /// <summary>
    /// The ID for the account that belongs to the scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// Represents total bytes that were scanned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalBytes")]
    public int? TotalBytes { get; init; }

    /// <summary>
    /// Represents the number of files that were scanned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileCount")]
    public int? FileCount { get; init; }

    /// <summary>
    /// List of volumes that were attached to the original instance to be scanned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedVolumes")]
    public IReadOnlyList<VolumeDetail>? AttachedVolumes { get; init; }

    /// <summary>
    /// Specifies the scan type that invoked the malware scan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanType")]
    public ScanType? ScanType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Scan? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DetectorId.ValueEquals(other.DetectorId)
            && AdminDetectorId.ValueEquals(other.AdminDetectorId)
            && ScanId.ValueEquals(other.ScanId)
            && ScanStatus.ValueEquals(other.ScanStatus)
            && FailureReason.ValueEquals(other.FailureReason)
            && ScanStartTime.ValueEquals(other.ScanStartTime)
            && ScanEndTime.ValueEquals(other.ScanEndTime)
            && TriggerDetails.ValueEquals(other.TriggerDetails)
            && ResourceDetails.ValueEquals(other.ResourceDetails)
            && ScanResultDetails.ValueEquals(other.ScanResultDetails)
            && AccountId.ValueEquals(other.AccountId)
            && TotalBytes.ValueEquals(other.TotalBytes)
            && FileCount.ValueEquals(other.FileCount)
            && AttachedVolumes.ValueEquals(other.AttachedVolumes)
            && ScanType.ValueEquals(other.ScanType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DetectorId);
        hash.AddValue(AdminDetectorId);
        hash.AddValue(ScanId);
        hash.AddValue(ScanStatus);
        hash.AddValue(FailureReason);
        hash.AddValue(ScanStartTime);
        hash.AddValue(ScanEndTime);
        hash.AddValue(TriggerDetails);
        hash.AddValue(ResourceDetails);
        hash.AddValue(ScanResultDetails);
        hash.AddValue(AccountId);
        hash.AddValue(TotalBytes);
        hash.AddValue(FileCount);
        hash.AddValue(AttachedVolumes);
        hash.AddValue(ScanType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
