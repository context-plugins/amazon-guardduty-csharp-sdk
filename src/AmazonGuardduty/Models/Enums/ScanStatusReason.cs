using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The reason for the scan status of this particular resource, if applicable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanStatusReason>))]
public sealed class ScanStatusReason : OpenStringEnum<ScanStatusReason>
{
    private ScanStatusReason(string value) : base(value)
    {
    }

    public static readonly ScanStatusReason AccessDenied = new("ACCESS_DENIED");

    public static readonly ScanStatusReason ResourceNotFound = new("RESOURCE_NOT_FOUND");

    public static readonly ScanStatusReason SnapshotSizeLimitExceeded = new("SNAPSHOT_SIZE_LIMIT_EXCEEDED");

    public static readonly ScanStatusReason ResourceUnavailable = new("RESOURCE_UNAVAILABLE");

    public static readonly ScanStatusReason InconsistentSource = new("INCONSISTENT_SOURCE");

    public static readonly ScanStatusReason IncrementalNoDifference = new("INCREMENTAL_NO_DIFFERENCE");

    public static readonly ScanStatusReason NoEbsVolumesFound = new("NO_EBS_VOLUMES_FOUND");

    public static readonly ScanStatusReason UnsupportedProductCodeType = new("UNSUPPORTED_PRODUCT_CODE_TYPE");

    public static readonly ScanStatusReason AmiSnapshotLimitExceeded = new("AMI_SNAPSHOT_LIMIT_EXCEEDED");

    public static readonly ScanStatusReason UnrelatedResources = new("UNRELATED_RESOURCES");

    public static readonly ScanStatusReason BaseResourceNotScanned = new("BASE_RESOURCE_NOT_SCANNED");

    public static readonly ScanStatusReason BaseCreatedAfterTarget = new("BASE_CREATED_AFTER_TARGET");

    public static readonly ScanStatusReason UnsupportedForIncremental = new("UNSUPPORTED_FOR_INCREMENTAL");

    public static readonly ScanStatusReason UnsupportedAmi = new("UNSUPPORTED_AMI");

    public static readonly ScanStatusReason UnsupportedSnapshot = new("UNSUPPORTED_SNAPSHOT");

    public static readonly ScanStatusReason UnsupportedCompositeRecoveryPoint = new(
        "UNSUPPORTED_COMPOSITE_RECOVERY_POINT");

    public static readonly ScanStatusReason AllFilesSkippedOrFailed = new("ALL_FILES_SKIPPED_OR_FAILED");

    public TResult Match<TResult>(Func<TResult> onAccessDenied,
        Func<TResult> onResourceNotFound,
        Func<TResult> onSnapshotSizeLimitExceeded,
        Func<TResult> onResourceUnavailable,
        Func<TResult> onInconsistentSource,
        Func<TResult> onIncrementalNoDifference,
        Func<TResult> onNoEbsVolumesFound,
        Func<TResult> onUnsupportedProductCodeType,
        Func<TResult> onAmiSnapshotLimitExceeded,
        Func<TResult> onUnrelatedResources,
        Func<TResult> onBaseResourceNotScanned,
        Func<TResult> onBaseCreatedAfterTarget,
        Func<TResult> onUnsupportedForIncremental,
        Func<TResult> onUnsupportedAmi,
        Func<TResult> onUnsupportedSnapshot,
        Func<TResult> onUnsupportedCompositeRecoveryPoint,
        Func<TResult> onAllFilesSkippedOrFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == ResourceNotFound => onResourceNotFound(),
            _ when this == SnapshotSizeLimitExceeded => onSnapshotSizeLimitExceeded(),
            _ when this == ResourceUnavailable => onResourceUnavailable(),
            _ when this == InconsistentSource => onInconsistentSource(),
            _ when this == IncrementalNoDifference => onIncrementalNoDifference(),
            _ when this == NoEbsVolumesFound => onNoEbsVolumesFound(),
            _ when this == UnsupportedProductCodeType => onUnsupportedProductCodeType(),
            _ when this == AmiSnapshotLimitExceeded => onAmiSnapshotLimitExceeded(),
            _ when this == UnrelatedResources => onUnrelatedResources(),
            _ when this == BaseResourceNotScanned => onBaseResourceNotScanned(),
            _ when this == BaseCreatedAfterTarget => onBaseCreatedAfterTarget(),
            _ when this == UnsupportedForIncremental => onUnsupportedForIncremental(),
            _ when this == UnsupportedAmi => onUnsupportedAmi(),
            _ when this == UnsupportedSnapshot => onUnsupportedSnapshot(),
            _ when this == UnsupportedCompositeRecoveryPoint => onUnsupportedCompositeRecoveryPoint(),
            _ when this == AllFilesSkippedOrFailed => onAllFilesSkippedOrFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDenied,
        Action onResourceNotFound,
        Action onSnapshotSizeLimitExceeded,
        Action onResourceUnavailable,
        Action onInconsistentSource,
        Action onIncrementalNoDifference,
        Action onNoEbsVolumesFound,
        Action onUnsupportedProductCodeType,
        Action onAmiSnapshotLimitExceeded,
        Action onUnrelatedResources,
        Action onBaseResourceNotScanned,
        Action onBaseCreatedAfterTarget,
        Action onUnsupportedForIncremental,
        Action onUnsupportedAmi,
        Action onUnsupportedSnapshot,
        Action onUnsupportedCompositeRecoveryPoint,
        Action onAllFilesSkippedOrFailed,
        Action<string> otherwise)
    {
        if (this == AccessDenied) onAccessDenied();
        else if (this == ResourceNotFound) onResourceNotFound();
        else if (this == SnapshotSizeLimitExceeded) onSnapshotSizeLimitExceeded();
        else if (this == ResourceUnavailable) onResourceUnavailable();
        else if (this == InconsistentSource) onInconsistentSource();
        else if (this == IncrementalNoDifference) onIncrementalNoDifference();
        else if (this == NoEbsVolumesFound) onNoEbsVolumesFound();
        else if (this == UnsupportedProductCodeType) onUnsupportedProductCodeType();
        else if (this == AmiSnapshotLimitExceeded) onAmiSnapshotLimitExceeded();
        else if (this == UnrelatedResources) onUnrelatedResources();
        else if (this == BaseResourceNotScanned) onBaseResourceNotScanned();
        else if (this == BaseCreatedAfterTarget) onBaseCreatedAfterTarget();
        else if (this == UnsupportedForIncremental) onUnsupportedForIncremental();
        else if (this == UnsupportedAmi) onUnsupportedAmi();
        else if (this == UnsupportedSnapshot) onUnsupportedSnapshot();
        else if (this == UnsupportedCompositeRecoveryPoint) onUnsupportedCompositeRecoveryPoint();
        else if (this == AllFilesSkippedOrFailed) onAllFilesSkippedOrFailed();
        else otherwise(Value);
    }
}
