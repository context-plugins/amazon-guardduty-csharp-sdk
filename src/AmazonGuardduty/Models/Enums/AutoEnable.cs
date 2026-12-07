using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Describes the status of the feature that is configured for the member accounts within the organization. NEW: Indicates that when a new account joins the organization, they will have the feature enabled automatically. ALL: Indicates that all accounts in the organization have the feature enabled automatically. This includes NEW accounts that join the organization and accounts that may have been suspended or removed from the organization in GuardDuty. NONE: Indicates that the feature will not be automatically enabled for any account in the organization. In this case, each account will be managed
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoEnable>))]
public sealed class AutoEnable : OpenStringEnum<AutoEnable>
{
    private AutoEnable(string value) : base(value)
    {
    }

    public static readonly AutoEnable New = new("NEW");

    public static readonly AutoEnable None = new("NONE");

    public static readonly AutoEnable All = new("ALL");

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
