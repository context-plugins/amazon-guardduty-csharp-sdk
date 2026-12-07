using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Ec2Instance
{
    /// <summary>
    /// The availability zone of the Amazon EC2 instance. For more information, see Availability zones in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The image description of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageDescription")]
    public string? ImageDescription { get; init; }

    /// <summary>
    /// The state of the Amazon EC2 instance. For more information, see Amazon EC2 instance state changes in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceState")]
    public string? InstanceState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public IamInstanceProfile? IamInstanceProfile { get; init; }

    /// <summary>
    /// Type of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services Outpost. This shows applicable Amazon Web Services Outposts instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The platform of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// The product code of the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<ProductCode>? ProductCodes { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2NetworkInterfaceUids")]
    public IReadOnlyList<string>? Ec2NetworkInterfaceUids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ec2Instance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && ImageDescription.ValueEquals(other.ImageDescription)
            && InstanceState.ValueEquals(other.InstanceState)
            && IamInstanceProfile.ValueEquals(other.IamInstanceProfile)
            && InstanceType.ValueEquals(other.InstanceType)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && Platform.ValueEquals(other.Platform)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && Ec2NetworkInterfaceUids.ValueEquals(other.Ec2NetworkInterfaceUids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(ImageDescription);
        hash.AddValue(InstanceState);
        hash.AddValue(IamInstanceProfile);
        hash.AddValue(InstanceType);
        hash.AddValue(OutpostArn);
        hash.AddValue(Platform);
        hash.AddValue(ProductCodes);
        hash.AddValue(Ec2NetworkInterfaceUids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
