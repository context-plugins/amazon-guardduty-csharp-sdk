using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record DetectorThreatintelsetRequestUpdateThreatIntelSet
{
    /// <summary>
    /// The unique ID that specifies the ThreatIntelSet that you want to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The updated URI of the file that contains the ThreateIntelSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// The updated Boolean value that specifies whether the ThreateIntelSet is active or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Activate")]
    public bool? Activate { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID that owns the Amazon S3 bucket specified in the location parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedBucketOwner")]
    public string? ExpectedBucketOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
