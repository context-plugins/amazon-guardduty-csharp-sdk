using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The assessed risk level of the investigated threat.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RiskLevelInvestigationSummary>))]
public sealed class RiskLevelInvestigationSummary : OpenStringEnum<RiskLevelInvestigationSummary>
{
    private RiskLevelInvestigationSummary(string value) : base(value)
    {
    }

    public static readonly RiskLevelInvestigationSummary Info = new("Info");

    public static readonly RiskLevelInvestigationSummary Low = new("Low");

    public static readonly RiskLevelInvestigationSummary Medium = new("Medium");

    public static readonly RiskLevelInvestigationSummary High = new("High");

    public static readonly RiskLevelInvestigationSummary Critical = new("Critical");

    public TResult Match<TResult>(Func<TResult> onInfo,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onCritical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Info => onInfo(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Critical => onCritical(),
            _ => otherwise(Value)
        };

    public void Match(Action onInfo,
        Action onLow,
        Action onMedium,
        Action onHigh,
        Action onCritical,
        Action<string> otherwise)
    {
        if (this == Info) onInfo();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Critical) onCritical();
        else otherwise(Value);
    }
}
