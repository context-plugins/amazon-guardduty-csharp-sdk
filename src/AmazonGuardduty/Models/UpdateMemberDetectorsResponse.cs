using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record UpdateMemberDetectorsResponse
{
    /// <summary>
    /// A list of member account IDs that were unable to be processed along with an explanation for why they were not processed.
    /// </summary>
    [JsonPropertyName("UnprocessedAccounts")]
    public required IReadOnlyList<UnprocessedAccount> UnprocessedAccounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateMemberDetectorsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UnprocessedAccounts.ValueEquals(other.UnprocessedAccounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UnprocessedAccounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
