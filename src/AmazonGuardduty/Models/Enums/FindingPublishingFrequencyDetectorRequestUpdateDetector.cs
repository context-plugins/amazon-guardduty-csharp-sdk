using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// An enum value that specifies how frequently findings are exported, such as to CloudWatch Events.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingPublishingFrequencyDetectorRequestUpdateDetector>))]
public sealed class FindingPublishingFrequencyDetectorRequestUpdateDetector : OpenStringEnum<FindingPublishingFrequencyDetectorRequestUpdateDetector>
{
    private FindingPublishingFrequencyDetectorRequestUpdateDetector(string value) : base(value)
    {
    }

    public static readonly FindingPublishingFrequencyDetectorRequestUpdateDetector FifteenMinutes = new(
        "FIFTEEN_MINUTES");

    public static readonly FindingPublishingFrequencyDetectorRequestUpdateDetector OneHour = new("ONE_HOUR");

    public static readonly FindingPublishingFrequencyDetectorRequestUpdateDetector SixHours = new("SIX_HOURS");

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
