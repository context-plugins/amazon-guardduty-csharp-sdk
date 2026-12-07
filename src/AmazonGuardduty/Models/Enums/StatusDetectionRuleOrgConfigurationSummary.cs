using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The configuration status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDetectionRuleOrgConfigurationSummary>))]
public sealed class StatusDetectionRuleOrgConfigurationSummary : OpenStringEnum<StatusDetectionRuleOrgConfigurationSummary>
{
    private StatusDetectionRuleOrgConfigurationSummary(string value) : base(value)
    {
    }

    public static readonly StatusDetectionRuleOrgConfigurationSummary Active = new("ACTIVE");

    public static readonly StatusDetectionRuleOrgConfigurationSummary Processing = new("PROCESSING");

    public static readonly StatusDetectionRuleOrgConfigurationSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onProcessing,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Processing => onProcessing(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onProcessing, Action onFailed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Processing) onProcessing();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
