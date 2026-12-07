using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates the auto-enablement configuration of GuardDuty or any of the corresponding protection plans for the member accounts in the organization. NEW: Indicates that when a new account joins the organization, they will have GuardDuty or any of the corresponding protection plans enabled automatically. ALL: Indicates that all accounts in the organization have GuardDuty and any of the corresponding protection plans enabled automatically. This includes NEW accounts that join the organization and accounts that may have been suspended or removed from the organization in GuardDuty. NONE: Indicates t
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoEnableOrganizationMembers>))]
public sealed class AutoEnableOrganizationMembers : OpenStringEnum<AutoEnableOrganizationMembers>
{
    private AutoEnableOrganizationMembers(string value) : base(value)
    {
    }

    public static readonly AutoEnableOrganizationMembers New = new("NEW");

    public static readonly AutoEnableOrganizationMembers All = new("ALL");

    public static readonly AutoEnableOrganizationMembers None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onAll,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == All => onAll(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew, Action onAll, Action onNone, Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == All) onAll();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
