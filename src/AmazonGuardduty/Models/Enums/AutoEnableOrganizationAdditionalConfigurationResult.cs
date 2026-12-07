using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Describes the status of the additional configuration that is configured for the member accounts within the organization. One of the following values is the status for the entire organization: NEW: Indicates that when a new account joins the organization, they will have the additional configuration enabled automatically. ALL: Indicates that all accounts in the organization have the additional configuration enabled automatically. This includes NEW accounts that join the organization and accounts that may have been suspended or removed from the organization in GuardDuty. It may take up to 24 hour
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoEnableOrganizationAdditionalConfigurationResult>))]
public sealed class AutoEnableOrganizationAdditionalConfigurationResult : OpenStringEnum<AutoEnableOrganizationAdditionalConfigurationResult>
{
    private AutoEnableOrganizationAdditionalConfigurationResult(string value) : base(value)
    {
    }

    public static readonly AutoEnableOrganizationAdditionalConfigurationResult New = new("NEW");

    public static readonly AutoEnableOrganizationAdditionalConfigurationResult None = new("NONE");

    public static readonly AutoEnableOrganizationAdditionalConfigurationResult All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onNone,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == None => onNone(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew, Action onNone, Action onAll, Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == None) onNone();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
