using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record AdminDisableRequest
{
    /// <summary>
    /// The Amazon Web Services Account ID for the organizations account to be disabled as a GuardDuty delegated administrator.
    /// </summary>
    [JsonPropertyName("AdminAccountId")]
    public required string AdminAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
