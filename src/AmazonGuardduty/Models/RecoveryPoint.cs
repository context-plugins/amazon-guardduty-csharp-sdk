using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record RecoveryPoint
{
    /// <summary>
    /// The name of the Amazon Web Services Backup vault that contains the name of the recovery point to be scanned.
    /// </summary>
    [JsonPropertyName("BackupVaultName")]
    public required string BackupVaultName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContinuousScanDetails")]
    public ContinuousScanDetails? ContinuousScanDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
