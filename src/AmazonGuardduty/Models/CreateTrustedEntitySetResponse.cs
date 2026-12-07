using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CreateTrustedEntitySetResponse
{
    /// <summary>
    /// The ID returned by GuardDuty after creation of the trusted entity set resource.
    /// </summary>
    [JsonPropertyName("TrustedEntitySetId")]
    public required string TrustedEntitySetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
