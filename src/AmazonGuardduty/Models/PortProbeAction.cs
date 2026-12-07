using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record PortProbeAction
{
    /// <summary>
    /// Indicates whether EC2 blocked the port probe to the instance, such as with an ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Blocked")]
    public bool? Blocked { get; init; }

    /// <summary>
    /// A list of objects related to port probe details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortProbeDetails")]
    public IReadOnlyList<PortProbeDetail>? PortProbeDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PortProbeAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Blocked.ValueEquals(other.Blocked)
            && PortProbeDetails.ValueEquals(other.PortProbeDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Blocked);
        hash.AddValue(PortProbeDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
