using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Denotes whether VPC flow logs is enabled as a data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFlowLogsConfigurationResult>))]
public sealed class StatusFlowLogsConfigurationResult : OpenStringEnum<StatusFlowLogsConfigurationResult>
{
    private StatusFlowLogsConfigurationResult(string value) : base(value)
    {
    }

    public static readonly StatusFlowLogsConfigurationResult Enabled = new("ENABLED");

    public static readonly StatusFlowLogsConfigurationResult Disabled = new("DISABLED");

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
