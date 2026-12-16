using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CloudDetails
{
    /// <summary>
    /// The cloud provider. Currently, only AWS is supported.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("Provider")]
    public string Provider { get; private init; } = "AWS";

    /// <summary>
    /// The Amazon Web Services Region in which the investigated resource resides.
    /// </summary>
    [JsonPropertyName("Region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID of the investigated resource.
    /// </summary>
    [JsonPropertyName("Account")]
    public required string Account
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
