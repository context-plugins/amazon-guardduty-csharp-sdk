using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates how the Amazon EKS add-on GuardDuty agent is managed for this EKS cluster. AUTO_MANAGED indicates GuardDuty deploys and manages updates for this resource. MANUAL indicates that you are responsible to deploy, update, and manage the Amazon EKS add-on GuardDuty agent for this resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagementTypeCoverageEksClusterDetails>))]
public sealed class ManagementTypeCoverageEksClusterDetails : OpenStringEnum<ManagementTypeCoverageEksClusterDetails>
{
    private ManagementTypeCoverageEksClusterDetails(string value) : base(value)
    {
    }

    public static readonly ManagementTypeCoverageEksClusterDetails AutoManaged = new("AUTO_MANAGED");

    public static readonly ManagementTypeCoverageEksClusterDetails Manual = new("MANUAL");

    public static readonly ManagementTypeCoverageEksClusterDetails Disabled = new("DISABLED");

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
