using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The current status of the investigation. Possible values are RUNNING, COMPLETED, and FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonGuardDutyInvestigationApi>))]
public sealed class StatusAmazonGuardDutyInvestigationApi : OpenStringEnum<StatusAmazonGuardDutyInvestigationApi>
{
    private StatusAmazonGuardDutyInvestigationApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonGuardDutyInvestigationApi Running = new("RUNNING");

    public static readonly StatusAmazonGuardDutyInvestigationApi Completed = new("COMPLETED");

    public static readonly StatusAmazonGuardDutyInvestigationApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
