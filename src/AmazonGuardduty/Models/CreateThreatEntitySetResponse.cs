using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CreateThreatEntitySetResponse
{
    /// <summary>
    /// The ID returned by GuardDuty after creation of the threat entity set resource.
    /// </summary>
    [JsonPropertyName("ThreatEntitySetId")]
    public required string ThreatEntitySetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
