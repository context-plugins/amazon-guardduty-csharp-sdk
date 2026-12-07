using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The name of the additional configuration that is configured for the member accounts within the organization. These values are applicable to only Runtime Monitoring protection plan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameOrganizationAdditionalConfigurationResult>))]
public sealed class NameOrganizationAdditionalConfigurationResult : OpenStringEnum<NameOrganizationAdditionalConfigurationResult>
{
    private NameOrganizationAdditionalConfigurationResult(string value) : base(value)
    {
    }

    public static readonly NameOrganizationAdditionalConfigurationResult EksAddonManagement = new(
        "EKS_ADDON_MANAGEMENT");

    public static readonly NameOrganizationAdditionalConfigurationResult EcsFargateAgentManagement = new(
        "ECS_FARGATE_AGENT_MANAGEMENT");

    public static readonly NameOrganizationAdditionalConfigurationResult Ec2AgentManagement = new(
        "EC2_AGENT_MANAGEMENT");

    public static readonly NameOrganizationAdditionalConfigurationResult RdsDataRisk = new("RDS_DATA_RISK");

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
