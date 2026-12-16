using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DescribePublishingDestinationResponse
{
    /// <summary>
    /// The ID of the publishing destination.
    /// </summary>
    [JsonPropertyName("DestinationId")]
    public required string DestinationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of publishing destination. Currently, only Amazon S3 buckets are supported.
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

    /// <summary>
    /// The time, in epoch millisecond format, at which GuardDuty was first unable to publish findings to the destination.
    /// </summary>
    [JsonPropertyName("PublishingFailureStartTimestamp")]
    public required int PublishingFailureStartTimestamp { get; init; }

    [JsonPropertyName("DestinationProperties")]
    public required DestinationProperties DestinationProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags of the publishing destination resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribePublishingDestinationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationId.ValueEquals(other.DestinationId)
            && DestinationType.ValueEquals(other.DestinationType)
            && Status.ValueEquals(other.Status)
            && PublishingFailureStartTimestamp.ValueEquals(other.PublishingFailureStartTimestamp)
            && DestinationProperties.ValueEquals(other.DestinationProperties)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationId);
        hash.AddValue(DestinationType);
        hash.AddValue(Status);
        hash.AddValue(PublishingFailureStartTimestamp);
        hash.AddValue(DestinationProperties);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
