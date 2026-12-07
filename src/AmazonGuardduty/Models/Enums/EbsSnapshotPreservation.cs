using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// An enum value representing possible snapshot preservation settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EbsSnapshotPreservation>))]
public sealed class EbsSnapshotPreservation : OpenStringEnum<EbsSnapshotPreservation>
{
    private EbsSnapshotPreservation(string value) : base(value)
    {
    }

    public static readonly EbsSnapshotPreservation NoRetention = new("NO_RETENTION");

    public static readonly EbsSnapshotPreservation RetentionWithFinding = new("RETENTION_WITH_FINDING");

    public TResult Match<TResult>(Func<TResult> onNoRetention,
        Func<TResult> onRetentionWithFinding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoRetention => onNoRetention(),
            _ when this == RetentionWithFinding => onRetentionWithFinding(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoRetention, Action onRetentionWithFinding, Action<string> otherwise)
    {
        if (this == NoRetention) onNoRetention();
        else if (this == RetentionWithFinding) onRetentionWithFinding();
        else otherwise(Value);
    }
}
