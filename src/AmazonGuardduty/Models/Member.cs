using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Member
{
    /// <summary>
    /// The ID of the member account.
    /// </summary>
    [JsonPropertyName("AccountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The detector ID of the member account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetectorId")]
    public string? DetectorId { get; init; }

    /// <summary>
    /// The administrator account ID.
    /// </summary>
    [JsonPropertyName("MasterId")]
    public required string MasterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The email address of the member account.
    /// </summary>
    [JsonPropertyName("Email")]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the relationship between the member and the administrator.
    /// </summary>
    [JsonPropertyName("RelationshipStatus")]
    public required string RelationshipStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the invitation was sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvitedAt")]
    public string? InvitedAt { get; init; }

    /// <summary>
    /// The last-updated timestamp of the member.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The administrator account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdministratorId")]
    public string? AdministratorId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
