using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Sequence
{
    /// <summary>
    /// Unique identifier of the attack sequence.
    /// </summary>
    [JsonPropertyName("Uid")]
    public required string Uid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the attack sequence.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Contains information about the actors involved in the attack sequence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Actors")]
    public IReadOnlyList<Actor>? Actors { get; init; }

    /// <summary>
    /// Contains information about the resources involved in the attack sequence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<ResourceV2>? Resources { get; init; }

    /// <summary>
    /// Contains information about the network endpoints that were used in the attack sequence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoints")]
    public IReadOnlyList<NetworkEndpoint>? Endpoints { get; init; }

    /// <summary>
    /// Contains information about the signals involved in the attack sequence.
    /// </summary>
    [JsonPropertyName("Signals")]
    public required IReadOnlyList<Signal> Signals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Contains information about the indicators observed in the attack sequence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SequenceIndicators")]
    public IReadOnlyList<Indicator>? SequenceIndicators { get; init; }

    /// <summary>
    /// Additional types of sequences that may be associated with the attack sequence finding, providing further context about the nature of the detected threat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalSequenceTypes")]
    public IReadOnlyList<string>? AdditionalSequenceTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Sequence? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uid.ValueEquals(other.Uid)
            && Description.ValueEquals(other.Description)
            && Actors.ValueEquals(other.Actors)
            && Resources.ValueEquals(other.Resources)
            && Endpoints.ValueEquals(other.Endpoints)
            && Signals.ValueEquals(other.Signals)
            && SequenceIndicators.ValueEquals(other.SequenceIndicators)
            && AdditionalSequenceTypes.ValueEquals(other.AdditionalSequenceTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uid);
        hash.AddValue(Description);
        hash.AddValue(Actors);
        hash.AddValue(Resources);
        hash.AddValue(Endpoints);
        hash.AddValue(Signals);
        hash.AddValue(SequenceIndicators);
        hash.AddValue(AdditionalSequenceTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
