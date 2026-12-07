using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates whether the guardrail intervened or not.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GuardrailAction>))]
public sealed class GuardrailAction : OpenStringEnum<GuardrailAction>
{
    private GuardrailAction(string value) : base(value)
    {
    }

    public static readonly GuardrailAction GuardrailIntervened = new("GUARDRAIL_INTERVENED");

    public static readonly GuardrailAction None = new("NONE");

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
