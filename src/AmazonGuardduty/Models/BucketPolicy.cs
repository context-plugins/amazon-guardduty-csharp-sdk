using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record BucketPolicy
{
    /// <summary>
    /// A value that indicates whether public read access for the bucket is enabled through a bucket policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowsPublicReadAccess")]
    public bool? AllowsPublicReadAccess { get; init; }

    /// <summary>
    /// A value that indicates whether public write access for the bucket is enabled through a bucket policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowsPublicWriteAccess")]
    public bool? AllowsPublicWriteAccess { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
