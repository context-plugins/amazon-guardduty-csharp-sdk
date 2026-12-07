using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates what manages the feature. A value of GUARDDUTY_POLICY means a GuardDuty policy manages the feature.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedByMemberFeaturesConfigurationResult>))]
public sealed class ManagedByMemberFeaturesConfigurationResult : OpenStringEnum<ManagedByMemberFeaturesConfigurationResult>
{
    private ManagedByMemberFeaturesConfigurationResult(string value) : base(value)
    {
    }

    public static readonly ManagedByMemberFeaturesConfigurationResult GuarddutyPolicy = new("GUARDDUTY_POLICY");

    public TResult Match<TResult>(Func<TResult> onGuarddutyPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GuarddutyPolicy => onGuarddutyPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onGuarddutyPolicy, Action<string> otherwise)
    {
        if (this == GuarddutyPolicy) onGuarddutyPolicy();
        else otherwise(Value);
    }
}
