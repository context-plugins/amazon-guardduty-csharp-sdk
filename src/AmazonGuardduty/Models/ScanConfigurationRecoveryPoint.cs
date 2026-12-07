using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ScanConfigurationRecoveryPoint
{
    /// <summary>
    /// The name of the Amazon Web Services Backup vault that contains the recovery point for the scanned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupVaultName")]
    public string? BackupVaultName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContinuousScanDetails")]
    public ScanConfigurationContinuousScanDetails? ContinuousScanDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
