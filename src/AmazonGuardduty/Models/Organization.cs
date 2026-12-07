using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Organization
{
    /// <summary>
    /// The Autonomous System Number (ASN) of the internet provider of the remote IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Asn")]
    public string? Asn { get; init; }

    /// <summary>
    /// The organization that registered this ASN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AsnOrg")]
    public string? AsnOrg { get; init; }

    /// <summary>
    /// The ISP information for the internet provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Isp")]
    public string? Isp { get; init; }

    /// <summary>
    /// The name of the internet provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Org")]
    public string? Org { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
