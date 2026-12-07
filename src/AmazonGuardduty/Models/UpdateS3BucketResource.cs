using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record UpdateS3BucketResource
{
    /// <summary>
    /// Information about the specified object prefixes. The S3 object will be scanned only if it belongs to any of the specified object prefixes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectPrefixes")]
    public IReadOnlyList<string>? ObjectPrefixes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateS3BucketResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ObjectPrefixes.ValueEquals(other.ObjectPrefixes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ObjectPrefixes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
