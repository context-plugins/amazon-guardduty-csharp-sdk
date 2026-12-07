using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record RdsLoginAttemptAction
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteIpDetails")]
    public RemoteIpDetails? RemoteIpDetails { get; init; }

    /// <summary>
    /// Indicates the login attributes used in the login attempt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoginAttributes")]
    public IReadOnlyList<LoginAttribute>? LoginAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RdsLoginAttemptAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RemoteIpDetails.ValueEquals(other.RemoteIpDetails)
            && LoginAttributes.ValueEquals(other.LoginAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RemoteIpDetails);
        hash.AddValue(LoginAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
