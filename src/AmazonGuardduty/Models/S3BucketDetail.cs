using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record S3BucketDetail
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name of the S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Describes whether the bucket is a source or destination bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The date and time the bucket was created at.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Owner")]
    public Owner? Owner { get; init; }

    /// <summary>
    /// All tags attached to the S3 bucket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultServerSideEncryption")]
    public DefaultServerSideEncryption? DefaultServerSideEncryption { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicAccess")]
    public PublicAccess? PublicAccess { get; init; }

    /// <summary>
    /// Information about the S3 object that was scanned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ObjectDetails")]
    public IReadOnlyList<S3ObjectDetail>? S3ObjectDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3BucketDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Owner.ValueEquals(other.Owner)
            && Tags.ValueEquals(other.Tags)
            && DefaultServerSideEncryption.ValueEquals(other.DefaultServerSideEncryption)
            && PublicAccess.ValueEquals(other.PublicAccess)
            && S3ObjectDetails.ValueEquals(other.S3ObjectDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(CreatedAt);
        hash.AddValue(Owner);
        hash.AddValue(Tags);
        hash.AddValue(DefaultServerSideEncryption);
        hash.AddValue(PublicAccess);
        hash.AddValue(S3ObjectDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
