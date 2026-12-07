using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The name of the feature.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameDetectorFeatureConfiguration>))]
public sealed class NameDetectorFeatureConfiguration : OpenStringEnum<NameDetectorFeatureConfiguration>
{
    private NameDetectorFeatureConfiguration(string value) : base(value)
    {
    }

    public static readonly NameDetectorFeatureConfiguration S3DataEvents = new("S3_DATA_EVENTS");

    public static readonly NameDetectorFeatureConfiguration EksAuditLogs = new("EKS_AUDIT_LOGS");

    public static readonly NameDetectorFeatureConfiguration EbsMalwareProtection = new("EBS_MALWARE_PROTECTION");

    public static readonly NameDetectorFeatureConfiguration RdsLoginEvents = new("RDS_LOGIN_EVENTS");

    public static readonly NameDetectorFeatureConfiguration LambdaNetworkLogs = new("LAMBDA_NETWORK_LOGS");

    public static readonly NameDetectorFeatureConfiguration EksRuntimeMonitoring = new("EKS_RUNTIME_MONITORING");

    public static readonly NameDetectorFeatureConfiguration RuntimeMonitoring = new("RUNTIME_MONITORING");

    public static readonly NameDetectorFeatureConfiguration AiProtection = new("AI_PROTECTION");

    public static readonly NameDetectorFeatureConfiguration AiAnalyst = new("AI_ANALYST");

    public TResult Match<TResult>(Func<TResult> onS3DataEvents,
        Func<TResult> onEksAuditLogs,
        Func<TResult> onEbsMalwareProtection,
        Func<TResult> onRdsLoginEvents,
        Func<TResult> onLambdaNetworkLogs,
        Func<TResult> onEksRuntimeMonitoring,
        Func<TResult> onRuntimeMonitoring,
        Func<TResult> onAiProtection,
        Func<TResult> onAiAnalyst,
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
            _ when this == AiAnalyst => onAiAnalyst(),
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
        Action onAiAnalyst,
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
        else if (this == AiAnalyst) onAiAnalyst();
        else otherwise(Value);
    }
}
