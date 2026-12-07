using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record Signal
{
    /// <summary>
    /// The unique identifier of the signal.
    /// </summary>
    [JsonPropertyName("Uid")]
    public required string Uid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the signal used to identify an attack sequence. Signals can be GuardDuty findings or activities observed in data sources that GuardDuty monitors. For more information, see Foundational data sources in the Amazon GuardDuty User Guide. A signal type can be one of the valid values listed in this API. Here are the related descriptions: FINDING - Individually generated GuardDuty finding. CLOUD_TRAIL - Activity observed from CloudTrail logs S3_DATA_EVENTS - Activity observed from CloudTrail data events for S3. Activities associated with this type will show up only when you have enabled G
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeSignal Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the signal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of the signal. For example, when signal type is FINDING, the signal name is the name of the finding.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the first finding or activity related to this signal was observed.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when this signal was last observed.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The timestamp when the first finding or activity related to this signal was observed.
    /// </summary>
    [JsonPropertyName("FirstSeenAt")]
    public required DateTimeOffset FirstSeenAt { get; init; }

    /// <summary>
    /// The timestamp when the last finding or activity related to this signal was observed.
    /// </summary>
    [JsonPropertyName("LastSeenAt")]
    public required DateTimeOffset LastSeenAt { get; init; }

    /// <summary>
    /// The severity associated with the signal. For more information about severity, see Findings severity levels in the Amazon GuardDuty User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public double? Severity { get; init; }

    /// <summary>
    /// The number of times this signal was observed.
    /// </summary>
    [JsonPropertyName("Count")]
    public required int Count { get; init; }

    /// <summary>
    /// Information about the unique identifiers of the resources involved in the signal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceUids")]
    public IReadOnlyList<string>? ResourceUids { get; init; }

    /// <summary>
    /// Information about the IDs of the threat actors involved in the signal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActorIds")]
    public IReadOnlyList<string>? ActorIds { get; init; }

    /// <summary>
    /// Information about the endpoint IDs associated with this signal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointIds")]
    public IReadOnlyList<string>? EndpointIds { get; init; }

    /// <summary>
    /// Contains information about the indicators associated with the signals.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SignalIndicators")]
    public IReadOnlyList<Indicator>? SignalIndicators { get; init; }

    /// <summary>
    /// Contains information about the activities, such as API calls, that were observed for this signal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Activities")]
    public IReadOnlyList<Activity>? Activities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Signal? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uid.ValueEquals(other.Uid)
            && Type.ValueEquals(other.Type)
            && Description.ValueEquals(other.Description)
            && Name.ValueEquals(other.Name)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && FirstSeenAt.ValueEquals(other.FirstSeenAt)
            && LastSeenAt.ValueEquals(other.LastSeenAt)
            && Severity.ValueEquals(other.Severity)
            && Count.ValueEquals(other.Count)
            && ResourceUids.ValueEquals(other.ResourceUids)
            && ActorIds.ValueEquals(other.ActorIds)
            && EndpointIds.ValueEquals(other.EndpointIds)
            && SignalIndicators.ValueEquals(other.SignalIndicators)
            && Activities.ValueEquals(other.Activities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uid);
        hash.AddValue(Type);
        hash.AddValue(Description);
        hash.AddValue(Name);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(FirstSeenAt);
        hash.AddValue(LastSeenAt);
        hash.AddValue(Severity);
        hash.AddValue(Count);
        hash.AddValue(ResourceUids);
        hash.AddValue(ActorIds);
        hash.AddValue(EndpointIds);
        hash.AddValue(SignalIndicators);
        hash.AddValue(Activities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
