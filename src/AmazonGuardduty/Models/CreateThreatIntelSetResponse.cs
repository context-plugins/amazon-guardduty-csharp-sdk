using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CreateThreatIntelSetResponse
{
    /// <summary>
    /// The ID of the ThreatIntelSet resource.
    /// </summary>
    [JsonPropertyName("ThreatIntelSetId")]
    public required string ThreatIntelSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
