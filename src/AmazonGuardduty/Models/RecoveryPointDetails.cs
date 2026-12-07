using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record RecoveryPointDetails
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the recovery point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecoveryPointArn")]
    public string? RecoveryPointArn { get; init; }

    /// <summary>
    /// The name of the backup vault containing the recovery point.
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
