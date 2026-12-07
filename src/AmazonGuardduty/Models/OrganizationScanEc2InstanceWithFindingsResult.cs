using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record OrganizationScanEc2InstanceWithFindingsResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsVolumes")]
    public OrganizationEbsVolumesResult? EbsVolumes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
