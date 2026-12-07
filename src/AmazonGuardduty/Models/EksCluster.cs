using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record EksCluster
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the Amazon EKS cluster involved in the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The timestamp indicating when the Amazon EKS cluster was created, in UTC format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The current status of the Amazon EKS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusEksCluster? Status { get; init; }

    /// <summary>
    /// The ID of the Amazon Virtual Private Cloud (Amazon VPC) associated with the Amazon EKS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// A list of unique identifiers for the Amazon EC2 instances that serve as worker nodes in the Amazon EKS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2InstanceUids")]
    public IReadOnlyList<string>? Ec2InstanceUids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EksCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Status.ValueEquals(other.Status)
            && VpcId.ValueEquals(other.VpcId)
            && Ec2InstanceUids.ValueEquals(other.Ec2InstanceUids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(CreatedAt);
        hash.AddValue(Status);
        hash.AddValue(VpcId);
        hash.AddValue(Ec2InstanceUids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
