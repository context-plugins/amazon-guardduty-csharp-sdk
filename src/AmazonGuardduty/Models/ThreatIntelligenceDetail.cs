using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ThreatIntelligenceDetail
{
    /// <summary>
    /// The name of the threat intelligence list that triggered the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreatListName")]
    public string? ThreatListName { get; init; }

    /// <summary>
    /// A list of names of the threats in the threat intelligence list that triggered the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreatNames")]
    public IReadOnlyList<string>? ThreatNames { get; init; }

    /// <summary>
    /// SHA256 of the file that generated the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreatFileSha256")]
    public string? ThreatFileSha256 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThreatIntelligenceDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ThreatListName.ValueEquals(other.ThreatListName)
            && ThreatNames.ValueEquals(other.ThreatNames)
            && ThreatFileSha256.ValueEquals(other.ThreatFileSha256)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ThreatListName);
        hash.AddValue(ThreatNames);
        hash.AddValue(ThreatFileSha256);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
