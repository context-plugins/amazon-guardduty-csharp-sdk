using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The condition to apply to the filter. For example, EQUALS or CONTAINS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Condition>))]
public sealed class Condition : OpenStringEnum<Condition>
{
    private Condition(string value) : base(value)
    {
    }

    public static readonly Condition EqualsMember = new("EQUALS");

    public static readonly Condition Contains = new("CONTAINS");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onContains,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == Contains => onContains(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember, Action onContains, Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == Contains) onContains();
        else otherwise(Value);
    }
}
