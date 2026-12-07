using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The confidence level of the investigation's assessment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfidenceInvestigationSummary>))]
public sealed class ConfidenceInvestigationSummary : OpenStringEnum<ConfidenceInvestigationSummary>
{
    private ConfidenceInvestigationSummary(string value) : base(value)
    {
    }

    public static readonly ConfidenceInvestigationSummary Unknown = new("Unknown");

    public static readonly ConfidenceInvestigationSummary Low = new("Low");

    public static readonly ConfidenceInvestigationSummary Medium = new("Medium");

    public static readonly ConfidenceInvestigationSummary High = new("High");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown, Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
