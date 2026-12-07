using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record BlockPublicAccess
{
    /// <summary>
    /// Indicates if S3 Block Public Access is set to IgnorePublicAcls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IgnorePublicAcls")]
    public bool? IgnorePublicAcls { get; init; }

    /// <summary>
    /// Indicates if S3 Block Public Access is set to RestrictPublicBuckets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestrictPublicBuckets")]
    public bool? RestrictPublicBuckets { get; init; }

    /// <summary>
    /// Indicates if S3 Block Public Access is set to BlockPublicAcls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockPublicAcls")]
    public bool? BlockPublicAcls { get; init; }

    /// <summary>
    /// Indicates if S3 Block Public Access is set to BlockPublicPolicy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockPublicPolicy")]
    public bool? BlockPublicPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
