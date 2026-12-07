using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates the status of the additional configuration that is set for the member account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMemberAdditionalConfigurationResult>))]
public sealed class StatusMemberAdditionalConfigurationResult : OpenStringEnum<StatusMemberAdditionalConfigurationResult>
{
    private StatusMemberAdditionalConfigurationResult(string value) : base(value)
    {
    }

    public static readonly StatusMemberAdditionalConfigurationResult Enabled = new("ENABLED");

    public static readonly StatusMemberAdditionalConfigurationResult Disabled = new("DISABLED");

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
