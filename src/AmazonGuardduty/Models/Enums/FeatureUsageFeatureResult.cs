using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The feature that generated the usage cost.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeatureUsageFeatureResult>))]
public sealed class FeatureUsageFeatureResult : OpenStringEnum<FeatureUsageFeatureResult>
{
    private FeatureUsageFeatureResult(string value) : base(value)
    {
    }

    public static readonly FeatureUsageFeatureResult FlowLogs = new("FLOW_LOGS");

    public static readonly FeatureUsageFeatureResult CloudTrail = new("CLOUD_TRAIL");

    public static readonly FeatureUsageFeatureResult DnsLogs = new("DNS_LOGS");

    public static readonly FeatureUsageFeatureResult S3DataEvents = new("S3_DATA_EVENTS");

    public static readonly FeatureUsageFeatureResult EksAuditLogs = new("EKS_AUDIT_LOGS");

    public static readonly FeatureUsageFeatureResult EbsMalwareProtection = new("EBS_MALWARE_PROTECTION");

    public static readonly FeatureUsageFeatureResult RdsLoginEvents = new("RDS_LOGIN_EVENTS");

    public static readonly FeatureUsageFeatureResult LambdaNetworkLogs = new("LAMBDA_NETWORK_LOGS");

    public static readonly FeatureUsageFeatureResult EksRuntimeMonitoring = new("EKS_RUNTIME_MONITORING");

    public static readonly FeatureUsageFeatureResult Ec2RuntimeMonitoring = new("EC2_RUNTIME_MONITORING");

    public static readonly FeatureUsageFeatureResult FargateRuntimeMonitoring = new("FARGATE_RUNTIME_MONITORING");

    public static readonly FeatureUsageFeatureResult RdsDbiProtectionProvisioned = new(
        "RDS_DBI_PROTECTION_PROVISIONED");

    public static readonly FeatureUsageFeatureResult RdsDbiProtectionServerless = new("RDS_DBI_PROTECTION_SERVERLESS");

    public static readonly FeatureUsageFeatureResult RdsDbiProtectionLimitless = new("RDS_DBI_PROTECTION_LIMITLESS");

    public static readonly FeatureUsageFeatureResult RdsDataActivityDbiProtectionProvisioned = new(
        "RDS_DATA_ACTIVITY_DBI_PROTECTION_PROVISIONED");

    public static readonly FeatureUsageFeatureResult RdsDataActivityDbiProtectionServerless = new(
        "RDS_DATA_ACTIVITY_DBI_PROTECTION_SERVERLESS");

    public static readonly FeatureUsageFeatureResult RdsDataActivityDbiProtectionLimitless = new(
        "RDS_DATA_ACTIVITY_DBI_PROTECTION_LIMITLESS");

    public static readonly FeatureUsageFeatureResult AiProtection = new("AI_PROTECTION");

    public TResult Match<TResult>(Func<TResult> onFlowLogs,
        Func<TResult> onCloudTrail,
        Func<TResult> onDnsLogs,
        Func<TResult> onS3DataEvents,
        Func<TResult> onEksAuditLogs,
        Func<TResult> onEbsMalwareProtection,
        Func<TResult> onRdsLoginEvents,
        Func<TResult> onLambdaNetworkLogs,
        Func<TResult> onEksRuntimeMonitoring,
        Func<TResult> onEc2RuntimeMonitoring,
        Func<TResult> onFargateRuntimeMonitoring,
        Func<TResult> onRdsDbiProtectionProvisioned,
        Func<TResult> onRdsDbiProtectionServerless,
        Func<TResult> onRdsDbiProtectionLimitless,
        Func<TResult> onRdsDataActivityDbiProtectionProvisioned,
        Func<TResult> onRdsDataActivityDbiProtectionServerless,
        Func<TResult> onRdsDataActivityDbiProtectionLimitless,
        Func<TResult> onAiProtection,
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
            _ when this == Ec2RuntimeMonitoring => onEc2RuntimeMonitoring(),
            _ when this == FargateRuntimeMonitoring => onFargateRuntimeMonitoring(),
            _ when this == RdsDbiProtectionProvisioned => onRdsDbiProtectionProvisioned(),
            _ when this == RdsDbiProtectionServerless => onRdsDbiProtectionServerless(),
            _ when this == RdsDbiProtectionLimitless => onRdsDbiProtectionLimitless(),
            _ when this == RdsDataActivityDbiProtectionProvisioned => onRdsDataActivityDbiProtectionProvisioned(),
            _ when this == RdsDataActivityDbiProtectionServerless => onRdsDataActivityDbiProtectionServerless(),
            _ when this == RdsDataActivityDbiProtectionLimitless => onRdsDataActivityDbiProtectionLimitless(),
            _ when this == AiProtection => onAiProtection(),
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
        Action onEc2RuntimeMonitoring,
        Action onFargateRuntimeMonitoring,
        Action onRdsDbiProtectionProvisioned,
        Action onRdsDbiProtectionServerless,
        Action onRdsDbiProtectionLimitless,
        Action onRdsDataActivityDbiProtectionProvisioned,
        Action onRdsDataActivityDbiProtectionServerless,
        Action onRdsDataActivityDbiProtectionLimitless,
        Action onAiProtection,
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
        else if (this == Ec2RuntimeMonitoring) onEc2RuntimeMonitoring();
        else if (this == FargateRuntimeMonitoring) onFargateRuntimeMonitoring();
        else if (this == RdsDbiProtectionProvisioned) onRdsDbiProtectionProvisioned();
        else if (this == RdsDbiProtectionServerless) onRdsDbiProtectionServerless();
        else if (this == RdsDbiProtectionLimitless) onRdsDbiProtectionLimitless();
        else if (this == RdsDataActivityDbiProtectionProvisioned) onRdsDataActivityDbiProtectionProvisioned();
        else if (this == RdsDataActivityDbiProtectionServerless) onRdsDataActivityDbiProtectionServerless();
        else if (this == RdsDataActivityDbiProtectionLimitless) onRdsDataActivityDbiProtectionLimitless();
        else if (this == AiProtection) onAiProtection();
        else otherwise(Value);
    }
}
