using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The status of the additional configuration that will be configured for the organization. Use one of the following values to configure the feature status for the entire organization: NEW: Indicates that when a new account joins the organization, they will have the additional configuration enabled automatically. ALL: Indicates that all accounts in the organization have the additional configuration enabled automatically. This includes NEW accounts that join the organization and accounts that may have been suspended or removed from the organization in GuardDuty. It may take up to 24 hours to updat
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoEnableOrganizationAdditionalConfiguration>))]
public sealed class AutoEnableOrganizationAdditionalConfiguration : OpenStringEnum<AutoEnableOrganizationAdditionalConfiguration>
{
    private AutoEnableOrganizationAdditionalConfiguration(string value) : base(value)
    {
    }

    public static readonly AutoEnableOrganizationAdditionalConfiguration New = new("NEW");

    public static readonly AutoEnableOrganizationAdditionalConfiguration None = new("NONE");

    public static readonly AutoEnableOrganizationAdditionalConfiguration All = new("ALL");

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
