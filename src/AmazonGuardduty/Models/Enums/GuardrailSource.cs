using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates whether the guardrail was applied on the input or output of the model invocation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GuardrailSource>))]
public sealed class GuardrailSource : OpenStringEnum<GuardrailSource>
{
    private GuardrailSource(string value) : base(value)
    {
    }

    public static readonly GuardrailSource Input = new("INPUT");

    public static readonly GuardrailSource Output = new("OUTPUT");

    public TResult Match<TResult>(Func<TResult> onInput, Func<TResult> onOutput, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Input => onInput(),
            _ when this == Output => onOutput(),
            _ => otherwise(Value)
        };

    public void Match(Action onInput, Action onOutput, Action<string> otherwise)
    {
        if (this == Input) onInput();
        else if (this == Output) onOutput();
        else otherwise(Value);
    }
}
