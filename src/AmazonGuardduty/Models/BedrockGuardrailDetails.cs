using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record BedrockGuardrailDetails
{
    /// <summary>
    /// The ARN of the Bedrock guardrail. This field is deprecated. Use the guardrails list instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GuardrailArn")]
    public string? GuardrailArn { get; init; }

    /// <summary>
    /// The version of the Bedrock guardrail. This field is deprecated. Use the guardrails list instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GuardrailVersion")]
    public string? GuardrailVersion { get; init; }

    /// <summary>
    /// The list of Bedrock guardrails associated with the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Guardrails")]
    public IReadOnlyList<BedrockGuardrail>? Guardrails { get; init; }

    /// <summary>
    /// Indicates whether the guardrail intervened or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GuardrailAction")]
    public GuardrailAction? GuardrailAction { get; init; }

    /// <summary>
    /// Indicates whether the guardrail was applied on the input or output of the model invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GuardrailSource")]
    public GuardrailSource? GuardrailSource { get; init; }

    /// <summary>
    /// The list of content policy filters that matched during the guardrail evaluation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentPolicyFilters")]
    public IReadOnlyList<ContentPolicyFilter>? ContentPolicyFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockGuardrailDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GuardrailArn.ValueEquals(other.GuardrailArn)
            && GuardrailVersion.ValueEquals(other.GuardrailVersion)
            && Guardrails.ValueEquals(other.Guardrails)
            && GuardrailAction.ValueEquals(other.GuardrailAction)
            && GuardrailSource.ValueEquals(other.GuardrailSource)
            && ContentPolicyFilters.ValueEquals(other.ContentPolicyFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GuardrailArn);
        hash.AddValue(GuardrailVersion);
        hash.AddValue(Guardrails);
        hash.AddValue(GuardrailAction);
        hash.AddValue(GuardrailSource);
        hash.AddValue(ContentPolicyFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
