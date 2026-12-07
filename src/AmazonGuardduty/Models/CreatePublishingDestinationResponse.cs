using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CreatePublishingDestinationResponse
{
    /// <summary>
    /// The ID of the publishing destination that is created.
    /// </summary>
    [JsonPropertyName("DestinationId")]
    public required string DestinationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
