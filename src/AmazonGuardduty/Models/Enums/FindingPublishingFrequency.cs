using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The publishing frequency of the finding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingPublishingFrequency>))]
public sealed class FindingPublishingFrequency : OpenStringEnum<FindingPublishingFrequency>
{
    private FindingPublishingFrequency(string value) : base(value)
    {
    }

    public static readonly FindingPublishingFrequency FifteenMinutes = new("FIFTEEN_MINUTES");

    public static readonly FindingPublishingFrequency OneHour = new("ONE_HOUR");

    public static readonly FindingPublishingFrequency SixHours = new("SIX_HOURS");

    public TResult Match<TResult>(Func<TResult> onFifteenMinutes,
        Func<TResult> onOneHour,
        Func<TResult> onSixHours,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FifteenMinutes => onFifteenMinutes(),
            _ when this == OneHour => onOneHour(),
            _ when this == SixHours => onSixHours(),
            _ => otherwise(Value)
        };

    public void Match(Action onFifteenMinutes, Action onOneHour, Action onSixHours, Action<string> otherwise)
    {
        if (this == FifteenMinutes) onFifteenMinutes();
        else if (this == OneHour) onOneHour();
        else if (this == SixHours) onSixHours();
        else otherwise(Value);
    }
}
