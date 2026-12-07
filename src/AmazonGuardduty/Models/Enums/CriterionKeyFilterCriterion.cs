using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// An enum value representing possible scan properties to match with given scan entries.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CriterionKeyFilterCriterion>))]
public sealed class CriterionKeyFilterCriterion : OpenStringEnum<CriterionKeyFilterCriterion>
{
    private CriterionKeyFilterCriterion(string value) : base(value)
    {
    }

    public static readonly CriterionKeyFilterCriterion Ec2InstanceArn = new("EC2_INSTANCE_ARN");

    public static readonly CriterionKeyFilterCriterion ScanId = new("SCAN_ID");

    public static readonly CriterionKeyFilterCriterion AccountId = new("ACCOUNT_ID");

    public static readonly CriterionKeyFilterCriterion GuarddutyFindingId = new("GUARDDUTY_FINDING_ID");

    public static readonly CriterionKeyFilterCriterion ScanStartTime = new("SCAN_START_TIME");

    public static readonly CriterionKeyFilterCriterion ScanStatus = new("SCAN_STATUS");

    public static readonly CriterionKeyFilterCriterion ScanType = new("SCAN_TYPE");

    public TResult Match<TResult>(Func<TResult> onEc2InstanceArn,
        Func<TResult> onScanId,
        Func<TResult> onAccountId,
        Func<TResult> onGuarddutyFindingId,
        Func<TResult> onScanStartTime,
        Func<TResult> onScanStatus,
        Func<TResult> onScanType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2InstanceArn => onEc2InstanceArn(),
            _ when this == ScanId => onScanId(),
            _ when this == AccountId => onAccountId(),
            _ when this == GuarddutyFindingId => onGuarddutyFindingId(),
            _ when this == ScanStartTime => onScanStartTime(),
            _ when this == ScanStatus => onScanStatus(),
            _ when this == ScanType => onScanType(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2InstanceArn,
        Action onScanId,
        Action onAccountId,
        Action onGuarddutyFindingId,
        Action onScanStartTime,
        Action onScanStatus,
        Action onScanType,
        Action<string> otherwise)
    {
        if (this == Ec2InstanceArn) onEc2InstanceArn();
        else if (this == ScanId) onScanId();
        else if (this == AccountId) onAccountId();
        else if (this == GuarddutyFindingId) onGuarddutyFindingId();
        else if (this == ScanStartTime) onScanStartTime();
        else if (this == ScanStatus) onScanStatus();
        else if (this == ScanType) onScanType();
        else otherwise(Value);
    }
}
