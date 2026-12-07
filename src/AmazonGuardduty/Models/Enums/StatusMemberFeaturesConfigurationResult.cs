using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates the status of the feature that is enabled for the detector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMemberFeaturesConfigurationResult>))]
public sealed class StatusMemberFeaturesConfigurationResult : OpenStringEnum<StatusMemberFeaturesConfigurationResult>
{
    private StatusMemberFeaturesConfigurationResult(string value) : base(value)
    {
    }

    public static readonly StatusMemberFeaturesConfigurationResult Enabled = new("ENABLED");

    public static readonly StatusMemberFeaturesConfigurationResult Disabled = new("DISABLED");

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
