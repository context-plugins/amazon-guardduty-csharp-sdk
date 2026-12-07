using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Evidence
{
    /// <summary>
    /// A list of threat intelligence details related to the evidence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreatIntelligenceDetails")]
    public IReadOnlyList<ThreatIntelligenceDetail>? ThreatIntelligenceDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Evidence? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThreatIntelligenceDetails.ValueEquals(other.ThreatIntelligenceDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThreatIntelligenceDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
