using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The resource type of the scanned resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScannedResourceType>))]
public sealed class ScannedResourceType : OpenStringEnum<ScannedResourceType>
{
    private ScannedResourceType(string value) : base(value)
    {
    }

    public static readonly ScannedResourceType EbsRecoveryPoint = new("EBS_RECOVERY_POINT");

    public static readonly ScannedResourceType EbsSnapshot = new("EBS_SNAPSHOT");

    public static readonly ScannedResourceType EbsVolume = new("EBS_VOLUME");

    public static readonly ScannedResourceType Ec2Ami = new("EC2_AMI");

    public static readonly ScannedResourceType Ec2Instance = new("EC2_INSTANCE");

    public static readonly ScannedResourceType Ec2RecoveryPoint = new("EC2_RECOVERY_POINT");

    public static readonly ScannedResourceType S3RecoveryPoint = new("S3_RECOVERY_POINT");

    public static readonly ScannedResourceType S3Bucket = new("S3_BUCKET");

    public static readonly ScannedResourceType S3PointInTimeRecovery = new("S3_POINT_IN_TIME_RECOVERY");

    public TResult Match<TResult>(Func<TResult> onEbsRecoveryPoint,
        Func<TResult> onEbsSnapshot,
        Func<TResult> onEbsVolume,
        Func<TResult> onEc2Ami,
        Func<TResult> onEc2Instance,
        Func<TResult> onEc2RecoveryPoint,
        Func<TResult> onS3RecoveryPoint,
        Func<TResult> onS3Bucket,
        Func<TResult> onS3PointInTimeRecovery,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EbsRecoveryPoint => onEbsRecoveryPoint(),
            _ when this == EbsSnapshot => onEbsSnapshot(),
            _ when this == EbsVolume => onEbsVolume(),
            _ when this == Ec2Ami => onEc2Ami(),
            _ when this == Ec2Instance => onEc2Instance(),
            _ when this == Ec2RecoveryPoint => onEc2RecoveryPoint(),
            _ when this == S3RecoveryPoint => onS3RecoveryPoint(),
            _ when this == S3Bucket => onS3Bucket(),
            _ when this == S3PointInTimeRecovery => onS3PointInTimeRecovery(),
            _ => otherwise(Value)
        };

    public void Match(Action onEbsRecoveryPoint,
        Action onEbsSnapshot,
        Action onEbsVolume,
        Action onEc2Ami,
        Action onEc2Instance,
        Action onEc2RecoveryPoint,
        Action onS3RecoveryPoint,
        Action onS3Bucket,
        Action onS3PointInTimeRecovery,
        Action<string> otherwise)
    {
        if (this == EbsRecoveryPoint) onEbsRecoveryPoint();
        else if (this == EbsSnapshot) onEbsSnapshot();
        else if (this == EbsVolume) onEbsVolume();
        else if (this == Ec2Ami) onEc2Ami();
        else if (this == Ec2Instance) onEc2Instance();
        else if (this == Ec2RecoveryPoint) onEc2RecoveryPoint();
        else if (this == S3RecoveryPoint) onS3RecoveryPoint();
        else if (this == S3Bucket) onS3Bucket();
        else if (this == S3PointInTimeRecovery) onS3PointInTimeRecovery();
        else otherwise(Value);
    }
}
