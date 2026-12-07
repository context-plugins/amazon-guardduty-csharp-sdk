using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record DetectorMemberInviteRequest
{
    /// <summary>
    /// A list of account IDs of the accounts that you want to invite to GuardDuty as members.
    /// </summary>
    [JsonPropertyName("AccountIds")]
    public required IReadOnlyList<string> AccountIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A Boolean value that specifies whether you want to disable email notification to the accounts that you are inviting to GuardDuty as members.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableEmailNotification")]
    public bool? DisableEmailNotification { get; init; }

    /// <summary>
    /// The invitation message that you want to send to the accounts that you're inviting to GuardDuty as members.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorMemberInviteRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIds.ValueEquals(other.AccountIds)
            && DisableEmailNotification.ValueEquals(other.DisableEmailNotification)
            && Message.ValueEquals(other.Message)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIds);
        hash.AddValue(DisableEmailNotification);
        hash.AddValue(Message);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
