using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// An enum value representing possible scan statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanStatus>))]
public sealed class ScanStatus : OpenStringEnum<ScanStatus>
{
    private ScanStatus(string value) : base(value)
    {
    }

    public static readonly ScanStatus Running = new("RUNNING");

    public static readonly ScanStatus Completed = new("COMPLETED");

    public static readonly ScanStatus Failed = new("FAILED");

    public static readonly ScanStatus Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onCompleted, Action onFailed, Action onSkipped, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
