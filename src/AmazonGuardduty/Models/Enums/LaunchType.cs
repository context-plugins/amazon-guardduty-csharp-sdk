using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The infrastructure type on which the Amazon ECS task runs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchType>))]
public sealed class LaunchType : OpenStringEnum<LaunchType>
{
    private LaunchType(string value) : base(value)
    {
    }

    public static readonly LaunchType Fargate = new("FARGATE");

    public static readonly LaunchType Ec2 = new("EC2");

    public TResult Match<TResult>(Func<TResult> onFargate, Func<TResult> onEc2, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fargate => onFargate(),
            _ when this == Ec2 => onEc2(),
            _ => otherwise(Value)
        };

    public void Match(Action onFargate, Action onEc2, Action<string> otherwise)
    {
        if (this == Fargate) onFargate();
        else if (this == Ec2) onEc2();
        else otherwise(Value);
    }
}
