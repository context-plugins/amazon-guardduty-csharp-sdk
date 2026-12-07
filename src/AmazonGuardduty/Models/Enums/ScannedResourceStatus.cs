using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The status of the scanned resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScannedResourceStatus>))]
public sealed class ScannedResourceStatus : OpenStringEnum<ScannedResourceStatus>
{
    private ScannedResourceStatus(string value) : base(value)
    {
    }

    public static readonly ScannedResourceStatus Running = new("RUNNING");

    public static readonly ScannedResourceStatus Completed = new("COMPLETED");

    public static readonly ScannedResourceStatus CompletedWithIssues = new("COMPLETED_WITH_ISSUES");

    public static readonly ScannedResourceStatus Failed = new("FAILED");

    public static readonly ScannedResourceStatus Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onCompletedWithIssues,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == CompletedWithIssues => onCompletedWithIssues(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning,
        Action onCompleted,
        Action onCompletedWithIssues,
        Action onFailed,
        Action onSkipped,
        Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == CompletedWithIssues) onCompletedWithIssues();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
