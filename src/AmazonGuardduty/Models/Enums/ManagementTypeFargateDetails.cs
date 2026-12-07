using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates how the GuardDuty security agent is managed for this resource. AUTO_MANAGED indicates that GuardDuty deploys and manages updates for this resource. DISABLED indicates that the deployment of the GuardDuty security agent is disabled for this resource. The MANUAL status doesn't apply to the Amazon Web Services Fargate (Amazon ECS only) woprkloads.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagementTypeFargateDetails>))]
public sealed class ManagementTypeFargateDetails : OpenStringEnum<ManagementTypeFargateDetails>
{
    private ManagementTypeFargateDetails(string value) : base(value)
    {
    }

    public static readonly ManagementTypeFargateDetails AutoManaged = new("AUTO_MANAGED");

    public static readonly ManagementTypeFargateDetails Manual = new("MANUAL");

    public static readonly ManagementTypeFargateDetails Disabled = new("DISABLED");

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
