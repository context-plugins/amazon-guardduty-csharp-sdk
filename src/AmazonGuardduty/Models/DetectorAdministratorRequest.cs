using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record DetectorAdministratorRequest
{
    /// <summary>
    /// The account ID of the GuardDuty administrator account whose invitation you're accepting.
    /// </summary>
    [JsonPropertyName("AdministratorId")]
    public required string AdministratorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value that is used to validate the administrator account to the member account.
    /// </summary>
    [JsonPropertyName("InvitationId")]
    public required string InvitationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
