using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates whether the guardrail intervened during the model invocation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GuardrailActionBedrockGuardrailResource>))]
public sealed class GuardrailActionBedrockGuardrailResource : OpenStringEnum<GuardrailActionBedrockGuardrailResource>
{
    private GuardrailActionBedrockGuardrailResource(string value) : base(value)
    {
    }

    public static readonly GuardrailActionBedrockGuardrailResource GuardrailIntervened = new("GUARDRAIL_INTERVENED");

    public static readonly GuardrailActionBedrockGuardrailResource None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onGuardrailIntervened,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GuardrailIntervened => onGuardrailIntervened(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onGuardrailIntervened, Action onNone, Action<string> otherwise)
    {
        if (this == GuardrailIntervened) onGuardrailIntervened();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
