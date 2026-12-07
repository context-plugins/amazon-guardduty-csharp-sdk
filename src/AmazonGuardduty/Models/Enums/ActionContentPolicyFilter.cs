using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The action taken by the guardrail filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionContentPolicyFilter>))]
public sealed class ActionContentPolicyFilter : OpenStringEnum<ActionContentPolicyFilter>
{
    private ActionContentPolicyFilter(string value) : base(value)
    {
    }

    public static readonly ActionContentPolicyFilter Blocked = new("BLOCKED");

    public static readonly ActionContentPolicyFilter None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onBlocked, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blocked => onBlocked(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlocked, Action onNone, Action<string> otherwise)
    {
        if (this == Blocked) onBlocked();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
