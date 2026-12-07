using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record EbsVolumesResult
{
    /// <summary>
    /// Describes whether scanning EBS volumes is enabled as a data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusEbsVolumesResult? Status { get; init; }

    /// <summary>
    /// Specifies the reason why scanning EBS volumes (Malware Protection) was not enabled as a data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public string? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
