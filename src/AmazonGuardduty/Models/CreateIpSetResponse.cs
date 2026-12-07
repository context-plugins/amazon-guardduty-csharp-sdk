using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CreateIpSetResponse
{
    /// <summary>
    /// The ID of the IPSet resource.
    /// </summary>
    [JsonPropertyName("IpSetId")]
    public required string IpSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
