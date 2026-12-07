using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record BedrockGuardrailResource
{
    /// <summary>
    /// The version of the Amazon Bedrock guardrail. Valid values are a numeric version, DRAFT, or ENFORCED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    /// <summary>
    /// Indicates whether the guardrail intervened during the model invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GuardrailAction")]
    public GuardrailActionBedrockGuardrailResource? GuardrailAction { get; init; }

    /// <summary>
    /// Indicates whether the guardrail was applied on the input or output of the model invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GuardrailSource")]
    public GuardrailSource? GuardrailSource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
