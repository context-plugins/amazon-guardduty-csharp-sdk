using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// A value that describes whether Kubernetes audit logs are enabled as a data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusKubernetesAuditLogsConfigurationResult>))]
public sealed class StatusKubernetesAuditLogsConfigurationResult : OpenStringEnum<StatusKubernetesAuditLogsConfigurationResult>
{
    private StatusKubernetesAuditLogsConfigurationResult(string value) : base(value)
    {
    }

    public static readonly StatusKubernetesAuditLogsConfigurationResult Enabled = new("ENABLED");

    public static readonly StatusKubernetesAuditLogsConfigurationResult Disabled = new("DISABLED");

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
