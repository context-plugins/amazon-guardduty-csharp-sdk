using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record UnprocessedAccount
{
    /// <summary>
    /// The Amazon Web Services account ID.
    /// </summary>
    [JsonPropertyName("AccountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A reason why the account hasn't been processed.
    /// </summary>
    [JsonPropertyName("Result")]
    public required string Result
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
