using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Name of the additional configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEksaddonmanagement>))]
public sealed class NameEksaddonmanagement : OpenStringEnum<NameEksaddonmanagement>
{
    private NameEksaddonmanagement(string value) : base(value)
    {
    }

    public static readonly NameEksaddonmanagement EksAddonManagement = new("EKS_ADDON_MANAGEMENT");

    public static readonly NameEksaddonmanagement EcsFargateAgentManagement = new("ECS_FARGATE_AGENT_MANAGEMENT");

    public static readonly NameEksaddonmanagement Ec2AgentManagement = new("EC2_AGENT_MANAGEMENT");

    public static readonly NameEksaddonmanagement RdsDataRisk = new("RDS_DATA_RISK");

    public TResult Match<TResult>(Func<TResult> onEksAddonManagement,
        Func<TResult> onEcsFargateAgentManagement,
        Func<TResult> onEc2AgentManagement,
        Func<TResult> onRdsDataRisk,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EksAddonManagement => onEksAddonManagement(),
            _ when this == EcsFargateAgentManagement => onEcsFargateAgentManagement(),
            _ when this == Ec2AgentManagement => onEc2AgentManagement(),
            _ when this == RdsDataRisk => onRdsDataRisk(),
            _ => otherwise(Value)
        };

    public void Match(Action onEksAddonManagement,
        Action onEcsFargateAgentManagement,
        Action onEc2AgentManagement,
        Action onRdsDataRisk,
        Action<string> otherwise)
    {
        if (this == EksAddonManagement) onEksAddonManagement();
        else if (this == EcsFargateAgentManagement) onEcsFargateAgentManagement();
        else if (this == Ec2AgentManagement) onEc2AgentManagement();
        else if (this == RdsDataRisk) onRdsDataRisk();
        else otherwise(Value);
    }
}
