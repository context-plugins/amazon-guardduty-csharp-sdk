using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The attribute by which to sort investigations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeNameAmazonGuardDutyInvestigationApi>))]
public sealed class AttributeNameAmazonGuardDutyInvestigationApi : OpenStringEnum<AttributeNameAmazonGuardDutyInvestigationApi>
{
    private AttributeNameAmazonGuardDutyInvestigationApi(string value) : base(value)
    {
    }

    public static readonly AttributeNameAmazonGuardDutyInvestigationApi StartTime = new("START_TIME");

    public static readonly AttributeNameAmazonGuardDutyInvestigationApi EndTime = new("END_TIME");

    public static readonly AttributeNameAmazonGuardDutyInvestigationApi Status = new("STATUS");

    public static readonly AttributeNameAmazonGuardDutyInvestigationApi RiskLevel = new("RISK_LEVEL");

    public static readonly AttributeNameAmazonGuardDutyInvestigationApi Confidence = new("CONFIDENCE");

    public TResult Match<TResult>(Func<TResult> onStartTime,
        Func<TResult> onEndTime,
        Func<TResult> onStatus,
        Func<TResult> onRiskLevel,
        Func<TResult> onConfidence,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StartTime => onStartTime(),
            _ when this == EndTime => onEndTime(),
            _ when this == Status => onStatus(),
            _ when this == RiskLevel => onRiskLevel(),
            _ when this == Confidence => onConfidence(),
            _ => otherwise(Value)
        };

    public void Match(Action onStartTime,
        Action onEndTime,
        Action onStatus,
        Action onRiskLevel,
        Action onConfidence,
        Action<string> otherwise)
    {
        if (this == StartTime) onStartTime();
        else if (this == EndTime) onEndTime();
        else if (this == Status) onStatus();
        else if (this == RiskLevel) onRiskLevel();
        else if (this == Confidence) onConfidence();
        else otherwise(Value);
    }
}
