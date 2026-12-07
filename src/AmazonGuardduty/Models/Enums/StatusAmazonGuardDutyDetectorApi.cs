using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Describes whether CloudTrail is enabled as a data source for the detector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonGuardDutyDetectorApi>))]
public sealed class StatusAmazonGuardDutyDetectorApi : OpenStringEnum<StatusAmazonGuardDutyDetectorApi>
{
    private StatusAmazonGuardDutyDetectorApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonGuardDutyDetectorApi Enabled = new("ENABLED");

    public static readonly StatusAmazonGuardDutyDetectorApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
