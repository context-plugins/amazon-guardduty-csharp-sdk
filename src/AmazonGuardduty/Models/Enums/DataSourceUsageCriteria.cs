using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DataSourceUsageCriteria>))]
public sealed class DataSourceUsageCriteria : OpenStringEnum<DataSourceUsageCriteria>
{
    private DataSourceUsageCriteria(string value) : base(value)
    {
    }

    public static readonly DataSourceUsageCriteria FlowLogs = new("FLOW_LOGS");

    public static readonly DataSourceUsageCriteria CloudTrail = new("CLOUD_TRAIL");

    public static readonly DataSourceUsageCriteria DnsLogs = new("DNS_LOGS");

    public static readonly DataSourceUsageCriteria S3Logs = new("S3_LOGS");

    public static readonly DataSourceUsageCriteria KubernetesAuditLogs = new("KUBERNETES_AUDIT_LOGS");

    public static readonly DataSourceUsageCriteria Ec2MalwareScan = new("EC2_MALWARE_SCAN");

    public TResult Match<TResult>(Func<TResult> onFlowLogs,
        Func<TResult> onCloudTrail,
        Func<TResult> onDnsLogs,
        Func<TResult> onS3Logs,
        Func<TResult> onKubernetesAuditLogs,
        Func<TResult> onEc2MalwareScan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FlowLogs => onFlowLogs(),
            _ when this == CloudTrail => onCloudTrail(),
            _ when this == DnsLogs => onDnsLogs(),
            _ when this == S3Logs => onS3Logs(),
            _ when this == KubernetesAuditLogs => onKubernetesAuditLogs(),
            _ when this == Ec2MalwareScan => onEc2MalwareScan(),
            _ => otherwise(Value)
        };

    public void Match(Action onFlowLogs,
        Action onCloudTrail,
        Action onDnsLogs,
        Action onS3Logs,
        Action onKubernetesAuditLogs,
        Action onEc2MalwareScan,
        Action<string> otherwise)
    {
        if (this == FlowLogs) onFlowLogs();
        else if (this == CloudTrail) onCloudTrail();
        else if (this == DnsLogs) onDnsLogs();
        else if (this == S3Logs) onS3Logs();
        else if (this == KubernetesAuditLogs) onKubernetesAuditLogs();
        else if (this == Ec2MalwareScan) onEc2MalwareScan();
        else otherwise(Value);
    }
}
