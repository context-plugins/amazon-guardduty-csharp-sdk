using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Resource
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessKeyDetails")]
    public AccessKeyDetails? AccessKeyDetails { get; init; }

    /// <summary>
    /// Contains information on the S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketDetails")]
    public IReadOnlyList<S3BucketDetail>? S3BucketDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceDetails")]
    public InstanceDetails? InstanceDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EksClusterDetails")]
    public EksClusterDetails? EksClusterDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KubernetesDetails")]
    public KubernetesDetails? KubernetesDetails { get; init; }

    /// <summary>
    /// The type of Amazon Web Services resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsVolumeDetails")]
    public EbsVolumeDetails? EbsVolumeDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EcsClusterDetails")]
    public EcsClusterDetails? EcsClusterDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerDetails")]
    public Container? ContainerDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LambdaDetails")]
    public LambdaDetails? LambdaDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsDbInstanceDetails")]
    public RdsDbInstanceDetails? RdsDbInstanceDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsLimitlessDbDetails")]
    public RdsLimitlessDbDetails? RdsLimitlessDbDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsDbUserDetails")]
    public RdsDbUserDetails? RdsDbUserDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsSnapshotDetails")]
    public EbsSnapshotDetails? EbsSnapshotDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2ImageDetails")]
    public Ec2ImageDetails? Ec2ImageDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecoveryPointDetails")]
    public RecoveryPointDetails? RecoveryPointDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BedrockGuardrailDetails")]
    public BedrockGuardrailDetails? BedrockGuardrailDetails { get; init; }

    /// <summary>
    /// Contains information about the AI models involved in a finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModelDetails")]
    public IReadOnlyList<ModelDetail>? ModelDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Resource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessKeyDetails.ValueEquals(other.AccessKeyDetails)
            && S3BucketDetails.ValueEquals(other.S3BucketDetails)
            && InstanceDetails.ValueEquals(other.InstanceDetails)
            && EksClusterDetails.ValueEquals(other.EksClusterDetails)
            && KubernetesDetails.ValueEquals(other.KubernetesDetails)
            && ResourceType.ValueEquals(other.ResourceType)
            && EbsVolumeDetails.ValueEquals(other.EbsVolumeDetails)
            && EcsClusterDetails.ValueEquals(other.EcsClusterDetails)
            && ContainerDetails.ValueEquals(other.ContainerDetails)
            && LambdaDetails.ValueEquals(other.LambdaDetails)
            && RdsDbInstanceDetails.ValueEquals(other.RdsDbInstanceDetails)
            && RdsLimitlessDbDetails.ValueEquals(other.RdsLimitlessDbDetails)
            && RdsDbUserDetails.ValueEquals(other.RdsDbUserDetails)
            && EbsSnapshotDetails.ValueEquals(other.EbsSnapshotDetails)
            && Ec2ImageDetails.ValueEquals(other.Ec2ImageDetails)
            && RecoveryPointDetails.ValueEquals(other.RecoveryPointDetails)
            && BedrockGuardrailDetails.ValueEquals(other.BedrockGuardrailDetails)
            && ModelDetails.ValueEquals(other.ModelDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessKeyDetails);
        hash.AddValue(S3BucketDetails);
        hash.AddValue(InstanceDetails);
        hash.AddValue(EksClusterDetails);
        hash.AddValue(KubernetesDetails);
        hash.AddValue(ResourceType);
        hash.AddValue(EbsVolumeDetails);
        hash.AddValue(EcsClusterDetails);
        hash.AddValue(ContainerDetails);
        hash.AddValue(LambdaDetails);
        hash.AddValue(RdsDbInstanceDetails);
        hash.AddValue(RdsLimitlessDbDetails);
        hash.AddValue(RdsDbUserDetails);
        hash.AddValue(EbsSnapshotDetails);
        hash.AddValue(Ec2ImageDetails);
        hash.AddValue(RecoveryPointDetails);
        hash.AddValue(BedrockGuardrailDetails);
        hash.AddValue(ModelDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
