using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Status of the additional configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMemberAdditionalConfiguration>))]
public sealed class StatusMemberAdditionalConfiguration : OpenStringEnum<StatusMemberAdditionalConfiguration>
{
    private StatusMemberAdditionalConfiguration(string value) : base(value)
    {
    }

    public static readonly StatusMemberAdditionalConfiguration Enabled = new("ENABLED");

    public static readonly StatusMemberAdditionalConfiguration Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
