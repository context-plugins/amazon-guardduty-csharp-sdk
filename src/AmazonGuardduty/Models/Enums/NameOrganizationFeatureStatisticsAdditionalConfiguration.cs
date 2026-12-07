using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Name of the additional configuration within a feature.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameOrganizationFeatureStatisticsAdditionalConfiguration>))]
public sealed class NameOrganizationFeatureStatisticsAdditionalConfiguration : OpenStringEnum<NameOrganizationFeatureStatisticsAdditionalConfiguration>
{
    private NameOrganizationFeatureStatisticsAdditionalConfiguration(string value) : base(value)
    {
    }

    public static readonly NameOrganizationFeatureStatisticsAdditionalConfiguration EksAddonManagement = new(
        "EKS_ADDON_MANAGEMENT");

    public static readonly NameOrganizationFeatureStatisticsAdditionalConfiguration EcsFargateAgentManagement = new(
        "ECS_FARGATE_AGENT_MANAGEMENT");

    public static readonly NameOrganizationFeatureStatisticsAdditionalConfiguration Ec2AgentManagement = new(
        "EC2_AGENT_MANAGEMENT");

    public static readonly NameOrganizationFeatureStatisticsAdditionalConfiguration RdsDataRisk = new("RDS_DATA_RISK");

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
