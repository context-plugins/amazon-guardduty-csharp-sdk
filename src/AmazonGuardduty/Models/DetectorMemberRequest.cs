using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record DetectorMemberRequest
{
    /// <summary>
    /// A list of account ID and email address pairs of the accounts that you want to associate with the GuardDuty administrator account.
    /// </summary>
    [JsonPropertyName("AccountDetails")]
    public required IReadOnlyList<AccountDetail> AccountDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorMemberRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountDetails.ValueEquals(other.AccountDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
