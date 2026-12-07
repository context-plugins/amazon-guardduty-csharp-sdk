using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The type of Amazon Web Services resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType Eks = new("EKS");

    public static readonly ResourceType Ecs = new("ECS");

    public static readonly ResourceType Ec2 = new("EC2");

    public TResult Match<TResult>(Func<TResult> onEks,
        Func<TResult> onEcs,
        Func<TResult> onEc2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Eks => onEks(),
            _ when this == Ecs => onEcs(),
            _ when this == Ec2 => onEc2(),
            _ => otherwise(Value)
        };

    public void Match(Action onEks, Action onEcs, Action onEc2, Action<string> otherwise)
    {
        if (this == Eks) onEks();
        else if (this == Ecs) onEcs();
        else if (this == Ec2) onEc2();
        else otherwise(Value);
    }
}
