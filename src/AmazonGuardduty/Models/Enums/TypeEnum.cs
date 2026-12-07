using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The type of content that was filtered by the guardrail.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum PromptAttack = new("PROMPT_ATTACK");

    public static readonly TypeEnum Jailbreak = new("JAILBREAK");

    public static readonly TypeEnum Hate = new("HATE");

    public static readonly TypeEnum Insults = new("INSULTS");

    public static readonly TypeEnum Sexual = new("SEXUAL");

    public static readonly TypeEnum Violence = new("VIOLENCE");

    public static readonly TypeEnum Misconduct = new("MISCONDUCT");

    public TResult Match<TResult>(Func<TResult> onPromptAttack,
        Func<TResult> onJailbreak,
        Func<TResult> onHate,
        Func<TResult> onInsults,
        Func<TResult> onSexual,
        Func<TResult> onViolence,
        Func<TResult> onMisconduct,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PromptAttack => onPromptAttack(),
            _ when this == Jailbreak => onJailbreak(),
            _ when this == Hate => onHate(),
            _ when this == Insults => onInsults(),
            _ when this == Sexual => onSexual(),
            _ when this == Violence => onViolence(),
            _ when this == Misconduct => onMisconduct(),
            _ => otherwise(Value)
        };

    public void Match(Action onPromptAttack,
        Action onJailbreak,
        Action onHate,
        Action onInsults,
        Action onSexual,
        Action onViolence,
        Action onMisconduct,
        Action<string> otherwise)
    {
        if (this == PromptAttack) onPromptAttack();
        else if (this == Jailbreak) onJailbreak();
        else if (this == Hate) onHate();
        else if (this == Insults) onInsults();
        else if (this == Sexual) onSexual();
        else if (this == Violence) onViolence();
        else if (this == Misconduct) onMisconduct();
        else otherwise(Value);
    }
}
