using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates the auto-enablement configuration of GuardDuty for the member accounts in the organization. You must provide a value for either autoEnableOrganizationMembers or autoEnable. Use one of the following configuration values for autoEnableOrganizationMembers: NEW: Indicates that when a new account joins the organization, they will have GuardDuty enabled automatically. ALL: Indicates that all accounts in the organization have GuardDuty enabled automatically. This includes NEW accounts that join the organization and accounts that may have been suspended or removed from the organization in Gu
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoEnableOrganizationMembersDetectorAdminRequest>))]
public sealed class AutoEnableOrganizationMembersDetectorAdminRequest : OpenStringEnum<AutoEnableOrganizationMembersDetectorAdminRequest>
{
    private AutoEnableOrganizationMembersDetectorAdminRequest(string value) : base(value)
    {
    }

    public static readonly AutoEnableOrganizationMembersDetectorAdminRequest New = new("NEW");

    public static readonly AutoEnableOrganizationMembersDetectorAdminRequest All = new("ALL");

    public static readonly AutoEnableOrganizationMembersDetectorAdminRequest None = new("NONE");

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
