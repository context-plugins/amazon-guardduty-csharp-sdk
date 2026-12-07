using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record AutonomousSystem
{
    /// <summary>
    /// Name associated with the Autonomous System (AS).
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique number that identifies the Autonomous System (AS).
    /// </summary>
    [JsonPropertyName("Number")]
    public required int Number { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
