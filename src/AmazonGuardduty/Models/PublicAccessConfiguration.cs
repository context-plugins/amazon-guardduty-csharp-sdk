using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record PublicAccessConfiguration
{
    /// <summary>
    /// Indicates whether or not there is a setting that allows public access to the Amazon S3 buckets through access control lists (ACLs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicAclAccess")]
    public PublicAclAccess? PublicAclAccess { get; init; }

    /// <summary>
    /// Indicates whether or not there is a setting that allows public access to the Amazon S3 bucket policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicPolicyAccess")]
    public PublicPolicyAccess? PublicPolicyAccess { get; init; }

    /// <summary>
    /// Indicates whether or not there is a setting that ignores all public access control lists (ACLs) on the Amazon S3 bucket and the objects that it contains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicAclIgnoreBehavior")]
    public PublicAclIgnoreBehavior? PublicAclIgnoreBehavior { get; init; }

    /// <summary>
    /// Indicates whether or not there is a setting that restricts access to the bucket with specified policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicBucketRestrictBehavior")]
    public PublicBucketRestrictBehavior? PublicBucketRestrictBehavior { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
