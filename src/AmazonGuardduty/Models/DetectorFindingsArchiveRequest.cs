using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record DetectorFindingsArchiveRequest
{
    /// <summary>
    /// The IDs of the findings that you want to archive.
    /// </summary>
    [JsonPropertyName("FindingIds")]
    public required IReadOnlyList<string> FindingIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorFindingsArchiveRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingIds.ValueEquals(other.FindingIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
