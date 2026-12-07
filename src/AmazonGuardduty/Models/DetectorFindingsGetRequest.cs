using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record DetectorFindingsGetRequest
{
    /// <summary>
    /// The IDs of the findings that you want to retrieve.
    /// </summary>
    [JsonPropertyName("FindingIds")]
    public required IReadOnlyList<string> FindingIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortCriteria")]
    public SortCriteria? SortCriteria { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorFindingsGetRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingIds.ValueEquals(other.FindingIds)
            && SortCriteria.ValueEquals(other.SortCriteria)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingIds);
        hash.AddValue(SortCriteria);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
