using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record KubernetesUserDetails
{
    /// <summary>
    /// The username of the user who called the Kubernetes API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// The user ID of the user who called the Kubernetes API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Uid")]
    public string? Uid { get; init; }

    /// <summary>
    /// The groups that include the user who called the Kubernetes API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    /// <summary>
    /// Entity that assumes the IAM role when Kubernetes RBAC permissions are assigned to that role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionName")]
    public IReadOnlyList<string>? SessionName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImpersonatedUser")]
    public ImpersonatedUser? ImpersonatedUser { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KubernetesUserDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Username.ValueEquals(other.Username)
            && Uid.ValueEquals(other.Uid)
            && Groups.ValueEquals(other.Groups)
            && SessionName.ValueEquals(other.SessionName)
            && ImpersonatedUser.ValueEquals(other.ImpersonatedUser)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Username);
        hash.AddValue(Uid);
        hash.AddValue(Groups);
        hash.AddValue(SessionName);
        hash.AddValue(ImpersonatedUser);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
