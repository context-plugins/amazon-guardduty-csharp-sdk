using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListCustomDetectionRuleOrgConfigurations>))]
public sealed class StatusListCustomDetectionRuleOrgConfigurations : OpenStringEnum<StatusListCustomDetectionRuleOrgConfigurations>
{
    private StatusListCustomDetectionRuleOrgConfigurations(string value) : base(value)
    {
    }

    public static readonly StatusListCustomDetectionRuleOrgConfigurations Active = new("ACTIVE");

    public static readonly StatusListCustomDetectionRuleOrgConfigurations Processing = new("PROCESSING");

    public static readonly StatusListCustomDetectionRuleOrgConfigurations Failed = new("FAILED");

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
