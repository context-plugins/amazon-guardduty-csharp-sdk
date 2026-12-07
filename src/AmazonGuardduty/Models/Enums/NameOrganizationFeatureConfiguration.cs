using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The name of the feature that will be configured for the organization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameOrganizationFeatureConfiguration>))]
public sealed class NameOrganizationFeatureConfiguration : OpenStringEnum<NameOrganizationFeatureConfiguration>
{
    private NameOrganizationFeatureConfiguration(string value) : base(value)
    {
    }

    public static readonly NameOrganizationFeatureConfiguration S3DataEvents = new("S3_DATA_EVENTS");

    public static readonly NameOrganizationFeatureConfiguration EksAuditLogs = new("EKS_AUDIT_LOGS");

    public static readonly NameOrganizationFeatureConfiguration EbsMalwareProtection = new("EBS_MALWARE_PROTECTION");

    public static readonly NameOrganizationFeatureConfiguration RdsLoginEvents = new("RDS_LOGIN_EVENTS");

    public static readonly NameOrganizationFeatureConfiguration LambdaNetworkLogs = new("LAMBDA_NETWORK_LOGS");

    public static readonly NameOrganizationFeatureConfiguration EksRuntimeMonitoring = new("EKS_RUNTIME_MONITORING");

    public static readonly NameOrganizationFeatureConfiguration RuntimeMonitoring = new("RUNTIME_MONITORING");

    public static readonly NameOrganizationFeatureConfiguration AiProtection = new("AI_PROTECTION");

    public TResult Match<TResult>(Func<TResult> onS3DataEvents,
        Func<TResult> onEksAuditLogs,
        Func<TResult> onEbsMalwareProtection,
        Func<TResult> onRdsLoginEvents,
        Func<TResult> onLambdaNetworkLogs,
        Func<TResult> onEksRuntimeMonitoring,
        Func<TResult> onRuntimeMonitoring,
        Func<TResult> onAiProtection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3DataEvents => onS3DataEvents(),
            _ when this == EksAuditLogs => onEksAuditLogs(),
            _ when this == EbsMalwareProtection => onEbsMalwareProtection(),
            _ when this == RdsLoginEvents => onRdsLoginEvents(),
            _ when this == LambdaNetworkLogs => onLambdaNetworkLogs(),
            _ when this == EksRuntimeMonitoring => onEksRuntimeMonitoring(),
            _ when this == RuntimeMonitoring => onRuntimeMonitoring(),
            _ when this == AiProtection => onAiProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3DataEvents,
        Action onEksAuditLogs,
        Action onEbsMalwareProtection,
        Action onRdsLoginEvents,
        Action onLambdaNetworkLogs,
        Action onEksRuntimeMonitoring,
        Action onRuntimeMonitoring,
        Action onAiProtection,
        Action<string> otherwise)
    {
        if (this == S3DataEvents) onS3DataEvents();
        else if (this == EksAuditLogs) onEksAuditLogs();
        else if (this == EbsMalwareProtection) onEbsMalwareProtection();
        else if (this == RdsLoginEvents) onRdsLoginEvents();
        else if (this == LambdaNetworkLogs) onLambdaNetworkLogs();
        else if (this == EksRuntimeMonitoring) onEksRuntimeMonitoring();
        else if (this == RuntimeMonitoring) onRuntimeMonitoring();
        else if (this == AiProtection) onAiProtection();
        else otherwise(Value);
    }
}
