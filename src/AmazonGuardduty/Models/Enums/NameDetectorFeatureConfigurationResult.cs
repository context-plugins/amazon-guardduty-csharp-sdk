using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates the name of the feature that can be enabled for the detector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameDetectorFeatureConfigurationResult>))]
public sealed class NameDetectorFeatureConfigurationResult : OpenStringEnum<NameDetectorFeatureConfigurationResult>
{
    private NameDetectorFeatureConfigurationResult(string value) : base(value)
    {
    }

    public static readonly NameDetectorFeatureConfigurationResult FlowLogs = new("FLOW_LOGS");

    public static readonly NameDetectorFeatureConfigurationResult CloudTrail = new("CLOUD_TRAIL");

    public static readonly NameDetectorFeatureConfigurationResult DnsLogs = new("DNS_LOGS");

    public static readonly NameDetectorFeatureConfigurationResult S3DataEvents = new("S3_DATA_EVENTS");

    public static readonly NameDetectorFeatureConfigurationResult EksAuditLogs = new("EKS_AUDIT_LOGS");

    public static readonly NameDetectorFeatureConfigurationResult EbsMalwareProtection = new("EBS_MALWARE_PROTECTION");

    public static readonly NameDetectorFeatureConfigurationResult RdsLoginEvents = new("RDS_LOGIN_EVENTS");

    public static readonly NameDetectorFeatureConfigurationResult LambdaNetworkLogs = new("LAMBDA_NETWORK_LOGS");

    public static readonly NameDetectorFeatureConfigurationResult EksRuntimeMonitoring = new("EKS_RUNTIME_MONITORING");

    public static readonly NameDetectorFeatureConfigurationResult RuntimeMonitoring = new("RUNTIME_MONITORING");

    public static readonly NameDetectorFeatureConfigurationResult AiProtection = new("AI_PROTECTION");

    public static readonly NameDetectorFeatureConfigurationResult AiAnalyst = new("AI_ANALYST");

    public TResult Match<TResult>(Func<TResult> onFlowLogs,
        Func<TResult> onCloudTrail,
        Func<TResult> onDnsLogs,
        Func<TResult> onS3DataEvents,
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
            _ when this == FlowLogs => onFlowLogs(),
            _ when this == CloudTrail => onCloudTrail(),
            _ when this == DnsLogs => onDnsLogs(),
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

    public void Match(Action onFlowLogs,
        Action onCloudTrail,
        Action onDnsLogs,
        Action onS3DataEvents,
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
        if (this == FlowLogs) onFlowLogs();
        else if (this == CloudTrail) onCloudTrail();
        else if (this == DnsLogs) onDnsLogs();
        else if (this == S3DataEvents) onS3DataEvents();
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
