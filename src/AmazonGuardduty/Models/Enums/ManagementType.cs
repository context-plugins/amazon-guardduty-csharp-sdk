using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates how the GuardDuty security agent is managed for this resource. AUTO_MANAGED indicates that GuardDuty deploys and manages updates for this resource. MANUAL indicates that you are responsible to deploy, update, and manage the GuardDuty security agent updates for this resource. The DISABLED status doesn't apply to Amazon EC2 instances and Amazon EKS clusters.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagementType>))]
public sealed class ManagementType : OpenStringEnum<ManagementType>
{
    private ManagementType(string value) : base(value)
    {
    }

    public static readonly ManagementType AutoManaged = new("AUTO_MANAGED");

    public static readonly ManagementType Manual = new("MANUAL");

    public static readonly ManagementType Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onAutoManaged,
        Func<TResult> onManual,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AutoManaged => onAutoManaged(),
            _ when this == Manual => onManual(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutoManaged, Action onManual, Action onDisabled, Action<string> otherwise)
    {
        if (this == AutoManaged) onAutoManaged();
        else if (this == Manual) onManual();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
