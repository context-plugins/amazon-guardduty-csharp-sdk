using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record ScannedResource
{
    /// <summary>
    /// Amazon Resource Name (ARN) of the scanned resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScannedResourceArn")]
    public string? ScannedResourceArn { get; init; }

    /// <summary>
    /// The resource type of the scanned resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScannedResourceType")]
    public ScannedResourceType? ScannedResourceType { get; init; }

    /// <summary>
    /// The status of the scanned resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScannedResourceStatus")]
    public ScannedResourceStatus? ScannedResourceStatus { get; init; }

    /// <summary>
    /// The reason for the scan status of this particular resource, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanStatusReason")]
    public ScanStatusReason? ScanStatusReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceDetails")]
    public ScannedResourceDetails? ResourceDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
