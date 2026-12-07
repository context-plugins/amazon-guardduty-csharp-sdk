using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record VolumeDetail
{
    /// <summary>
    /// EBS volume ARN information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeArn")]
    public string? VolumeArn { get; init; }

    /// <summary>
    /// The EBS volume type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeType")]
    public string? VolumeType { get; init; }

    /// <summary>
    /// The device name for the EBS volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceName")]
    public string? DeviceName { get; init; }

    /// <summary>
    /// EBS volume size in GB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeSizeInGB")]
    public int? VolumeSizeInGb { get; init; }

    /// <summary>
    /// EBS volume encryption type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionType")]
    public string? EncryptionType { get; init; }

    /// <summary>
    /// Snapshot ARN of the EBS volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotArn")]
    public string? SnapshotArn { get; init; }

    /// <summary>
    /// KMS key ARN used to encrypt the EBS volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
