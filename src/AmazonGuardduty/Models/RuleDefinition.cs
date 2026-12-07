using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record RuleDefinition
{
    /// <summary>
    /// The detection logic expression for the rule.
    /// </summary>
    [JsonPropertyName("Expression")]
    public required string Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
