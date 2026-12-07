using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record AutoscalingAutoScalingGroup
{
    /// <summary>
    /// A list of unique identifiers for the compromised Amazon EC2 instances that are part of the same Auto Scaling Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2InstanceUids")]
    public IReadOnlyList<string>? Ec2InstanceUids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoscalingAutoScalingGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ec2InstanceUids.ValueEquals(other.Ec2InstanceUids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ec2InstanceUids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
