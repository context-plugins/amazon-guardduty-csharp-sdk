using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// A value that describes whether S3 data event logs are automatically enabled for new members of the organization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusS3LogsConfigurationResult>))]
public sealed class StatusS3LogsConfigurationResult : OpenStringEnum<StatusS3LogsConfigurationResult>
{
    private StatusS3LogsConfigurationResult(string value) : base(value)
    {
    }

    public static readonly StatusS3LogsConfigurationResult Enabled = new("ENABLED");

    public static readonly StatusS3LogsConfigurationResult Disabled = new("DISABLED");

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
