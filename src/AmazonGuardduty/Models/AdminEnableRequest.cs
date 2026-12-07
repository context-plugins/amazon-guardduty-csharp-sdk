using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record AdminEnableRequest
{
    /// <summary>
    /// The Amazon Web Services account ID for the organization account to be enabled as a GuardDuty delegated administrator.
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
