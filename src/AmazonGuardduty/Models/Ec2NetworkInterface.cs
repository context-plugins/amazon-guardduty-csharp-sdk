using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Ec2NetworkInterface
{
    /// <summary>
    /// A list of IPv6 addresses for the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Addresses")]
    public IReadOnlyList<string>? Ipv6Addresses { get; init; }

    /// <summary>
    /// Other private IP address information of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddresses")]
    public IReadOnlyList<PrivateIpAddressDetails>? PrivateIpAddresses { get; init; }

    /// <summary>
    /// The public IP address of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIp")]
    public string? PublicIp { get; init; }

    /// <summary>
    /// The security groups associated with the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<SecurityGroup>? SecurityGroups { get; init; }

    /// <summary>
    /// The subnet ID of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubNetId")]
    public string? SubNetId { get; init; }

    /// <summary>
    /// The VPC ID of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ec2NetworkInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ipv6Addresses.ValueEquals(other.Ipv6Addresses)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && PublicIp.ValueEquals(other.PublicIp)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && SubNetId.ValueEquals(other.SubNetId)
            && VpcId.ValueEquals(other.VpcId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ipv6Addresses);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(PublicIp);
        hash.AddValue(SecurityGroups);
        hash.AddValue(SubNetId);
        hash.AddValue(VpcId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
