using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The data source that the rule analyzes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataSource>))]
public sealed class DataSource : OpenStringEnum<DataSource>
{
    private DataSource(string value) : base(value)
    {
    }

    public static readonly DataSource CloudTrailManagementEvent = new("CloudTrailManagementEvent");

    public static readonly DataSource RuntimeMonitoring = new("RuntimeMonitoring");

    public TResult Match<TResult>(Func<TResult> onCloudTrailManagementEvent,
        Func<TResult> onRuntimeMonitoring,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrailManagementEvent => onCloudTrailManagementEvent(),
            _ when this == RuntimeMonitoring => onRuntimeMonitoring(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrailManagementEvent, Action onRuntimeMonitoring, Action<string> otherwise)
    {
        if (this == CloudTrailManagementEvent) onCloudTrailManagementEvent();
        else if (this == RuntimeMonitoring) onRuntimeMonitoring();
        else otherwise(Value);
    }
}
