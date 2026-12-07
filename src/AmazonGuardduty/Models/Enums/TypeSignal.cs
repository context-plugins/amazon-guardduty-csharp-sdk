using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The type of the signal used to identify an attack sequence. Signals can be GuardDuty findings or activities observed in data sources that GuardDuty monitors. For more information, see Foundational data sources in the Amazon GuardDuty User Guide. A signal type can be one of the valid values listed in this API. Here are the related descriptions: FINDING - Individually generated GuardDuty finding. CLOUD_TRAIL - Activity observed from CloudTrail logs S3_DATA_EVENTS - Activity observed from CloudTrail data events for S3. Activities associated with this type will show up only when you have enabled G
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSignal>))]
public sealed class TypeSignal : OpenStringEnum<TypeSignal>
{
    private TypeSignal(string value) : base(value)
    {
    }

    public static readonly TypeSignal Finding = new("FINDING");

    public static readonly TypeSignal CloudTrail = new("CLOUD_TRAIL");

    public static readonly TypeSignal S3DataEvents = new("S3_DATA_EVENTS");

    public static readonly TypeSignal EksAuditLogs = new("EKS_AUDIT_LOGS");

    public static readonly TypeSignal FlowLogs = new("FLOW_LOGS");

    public static readonly TypeSignal DnsLogs = new("DNS_LOGS");

    public static readonly TypeSignal RuntimeMonitoring = new("RUNTIME_MONITORING");

    public TResult Match<TResult>(Func<TResult> onFinding,
        Func<TResult> onCloudTrail,
        Func<TResult> onS3DataEvents,
        Func<TResult> onEksAuditLogs,
        Func<TResult> onFlowLogs,
        Func<TResult> onDnsLogs,
        Func<TResult> onRuntimeMonitoring,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Finding => onFinding(),
            _ when this == CloudTrail => onCloudTrail(),
            _ when this == S3DataEvents => onS3DataEvents(),
            _ when this == EksAuditLogs => onEksAuditLogs(),
            _ when this == FlowLogs => onFlowLogs(),
            _ when this == DnsLogs => onDnsLogs(),
            _ when this == RuntimeMonitoring => onRuntimeMonitoring(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinding,
        Action onCloudTrail,
        Action onS3DataEvents,
        Action onEksAuditLogs,
        Action onFlowLogs,
        Action onDnsLogs,
        Action onRuntimeMonitoring,
        Action<string> otherwise)
    {
        if (this == Finding) onFinding();
        else if (this == CloudTrail) onCloudTrail();
        else if (this == S3DataEvents) onS3DataEvents();
        else if (this == EksAuditLogs) onEksAuditLogs();
        else if (this == FlowLogs) onFlowLogs();
        else if (this == DnsLogs) onDnsLogs();
        else if (this == RuntimeMonitoring) onRuntimeMonitoring();
        else otherwise(Value);
    }
}
