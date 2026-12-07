using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The name of the field to filter by.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAmazonGuardDutyCustomDetectionRuleApi>))]
public sealed class NameAmazonGuardDutyCustomDetectionRuleApi : OpenStringEnum<NameAmazonGuardDutyCustomDetectionRuleApi>
{
    private NameAmazonGuardDutyCustomDetectionRuleApi(string value) : base(value)
    {
    }

    public static readonly NameAmazonGuardDutyCustomDetectionRuleApi Name = new("name");

    public static readonly NameAmazonGuardDutyCustomDetectionRuleApi Description = new("description");

    public static readonly NameAmazonGuardDutyCustomDetectionRuleApi DataSource = new("dataSource");

    public static readonly NameAmazonGuardDutyCustomDetectionRuleApi Severity = new("severity");

    public static readonly NameAmazonGuardDutyCustomDetectionRuleApi Tactic = new("tactic");

    public static readonly NameAmazonGuardDutyCustomDetectionRuleApi Technique = new("technique");

    public static readonly NameAmazonGuardDutyCustomDetectionRuleApi Service = new("service");

    public TResult Match<TResult>(Func<TResult> onName,
        Func<TResult> onDescription,
        Func<TResult> onDataSource,
        Func<TResult> onSeverity,
        Func<TResult> onTactic,
        Func<TResult> onTechnique,
        Func<TResult> onService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Name => onName(),
            _ when this == Description => onDescription(),
            _ when this == DataSource => onDataSource(),
            _ when this == Severity => onSeverity(),
            _ when this == Tactic => onTactic(),
            _ when this == Technique => onTechnique(),
            _ when this == Service => onService(),
            _ => otherwise(Value)
        };

    public void Match(Action onName,
        Action onDescription,
        Action onDataSource,
        Action onSeverity,
        Action onTactic,
        Action onTechnique,
        Action onService,
        Action<string> otherwise)
    {
        if (this == Name) onName();
        else if (this == Description) onDescription();
        else if (this == DataSource) onDataSource();
        else if (this == Severity) onSeverity();
        else if (this == Tactic) onTactic();
        else if (this == Technique) onTechnique();
        else if (this == Service) onService();
        else otherwise(Value);
    }
}
