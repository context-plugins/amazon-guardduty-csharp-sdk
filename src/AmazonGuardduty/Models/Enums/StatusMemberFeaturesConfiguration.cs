using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The status of the feature.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMemberFeaturesConfiguration>))]
public sealed class StatusMemberFeaturesConfiguration : OpenStringEnum<StatusMemberFeaturesConfiguration>
{
    private StatusMemberFeaturesConfiguration(string value) : base(value)
    {
    }

    public static readonly StatusMemberFeaturesConfiguration Enabled = new("ENABLED");

    public static readonly StatusMemberFeaturesConfiguration Disabled = new("DISABLED");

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
