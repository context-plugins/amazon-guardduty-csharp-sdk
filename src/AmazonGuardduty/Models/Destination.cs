using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record Destination
{
    /// <summary>
    /// The unique ID of the publishing destination.
    /// </summary>
    [JsonPropertyName("DestinationId")]
    public required string DestinationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of resource used for the publishing destination. Currently, only Amazon S3 buckets are supported.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("DestinationType")]
    public string DestinationType { get; private init; } = "S3";

    /// <summary>
    /// The status of the publishing destination.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusPendingverification Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
