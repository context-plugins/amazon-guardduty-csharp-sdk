using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The name of the feature for which the free trial is configured.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAmazonGuardDutyDetectorApi>))]
public sealed class NameAmazonGuardDutyDetectorApi : OpenStringEnum<NameAmazonGuardDutyDetectorApi>
{
    private NameAmazonGuardDutyDetectorApi(string value) : base(value)
    {
    }

    public static readonly NameAmazonGuardDutyDetectorApi FlowLogs = new("FLOW_LOGS");

    public static readonly NameAmazonGuardDutyDetectorApi CloudTrail = new("CLOUD_TRAIL");

    public static readonly NameAmazonGuardDutyDetectorApi DnsLogs = new("DNS_LOGS");

    public static readonly NameAmazonGuardDutyDetectorApi S3DataEvents = new("S3_DATA_EVENTS");

    public static readonly NameAmazonGuardDutyDetectorApi EksAuditLogs = new("EKS_AUDIT_LOGS");

    public static readonly NameAmazonGuardDutyDetectorApi EbsMalwareProtection = new("EBS_MALWARE_PROTECTION");

    public static readonly NameAmazonGuardDutyDetectorApi RdsLoginEvents = new("RDS_LOGIN_EVENTS");

    public static readonly NameAmazonGuardDutyDetectorApi LambdaNetworkLogs = new("LAMBDA_NETWORK_LOGS");

    public static readonly NameAmazonGuardDutyDetectorApi EksRuntimeMonitoring = new("EKS_RUNTIME_MONITORING");

    public static readonly NameAmazonGuardDutyDetectorApi Ec2RuntimeMonitoring = new("EC2_RUNTIME_MONITORING");

    public static readonly NameAmazonGuardDutyDetectorApi FargateRuntimeMonitoring = new("FARGATE_RUNTIME_MONITORING");

    public static readonly NameAmazonGuardDutyDetectorApi AiProtection = new("AI_PROTECTION");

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
        else if (this == AiProtection) onAiProtection();
        else otherwise(Value);
    }
}
