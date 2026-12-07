using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record S3Bucket
{
    /// <summary>
    /// The owner ID of the associated S3Amazon S3bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The timestamp at which the Amazon S3 bucket was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The type of encryption used for the Amazon S3 buckets and its objects. For more information, see Protecting data with server-side encryption in the Amazon S3 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionType")]
    public string? EncryptionType { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the encryption key that is used to encrypt the Amazon S3 bucket and its objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    /// <summary>
    /// Describes the effective permissions on this S3 bucket, after factoring all the attached policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectivePermission")]
    public string? EffectivePermission { get; init; }

    /// <summary>
    /// Indicates whether or not the public read access is allowed for an Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicReadAccess")]
    public PublicReadAccess? PublicReadAccess { get; init; }

    /// <summary>
    /// Indicates whether or not the public write access is allowed for an Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicWriteAccess")]
    public PublicWriteAccess? PublicWriteAccess { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountPublicAccess")]
    public PublicAccessConfiguration? AccountPublicAccess { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BucketPublicAccess")]
    public PublicAccessConfiguration? BucketPublicAccess { get; init; }

    /// <summary>
    /// Represents a list of Amazon S3 object identifiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ObjectUids")]
    public IReadOnlyList<string>? S3ObjectUids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3Bucket? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && EncryptionType.ValueEquals(other.EncryptionType)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && EffectivePermission.ValueEquals(other.EffectivePermission)
            && PublicReadAccess.ValueEquals(other.PublicReadAccess)
            && PublicWriteAccess.ValueEquals(other.PublicWriteAccess)
            && AccountPublicAccess.ValueEquals(other.AccountPublicAccess)
            && BucketPublicAccess.ValueEquals(other.BucketPublicAccess)
            && S3ObjectUids.ValueEquals(other.S3ObjectUids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(CreatedAt);
        hash.AddValue(EncryptionType);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(EffectivePermission);
        hash.AddValue(PublicReadAccess);
        hash.AddValue(PublicWriteAccess);
        hash.AddValue(AccountPublicAccess);
        hash.AddValue(BucketPublicAccess);
        hash.AddValue(S3ObjectUids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
