using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The current status of the Amazon ECS cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEcsCluster>))]
public sealed class StatusEcsCluster : OpenStringEnum<StatusEcsCluster>
{
    private StatusEcsCluster(string value) : base(value)
    {
    }

    public static readonly StatusEcsCluster Active = new("ACTIVE");

    public static readonly StatusEcsCluster Provisioning = new("PROVISIONING");

    public static readonly StatusEcsCluster Deprovisioning = new("DEPROVISIONING");

    public static readonly StatusEcsCluster Failed = new("FAILED");

    public static readonly StatusEcsCluster Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onProvisioning,
        Func<TResult> onDeprovisioning,
        Func<TResult> onFailed,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Provisioning => onProvisioning(),
            _ when this == Deprovisioning => onDeprovisioning(),
            _ when this == Failed => onFailed(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onProvisioning,
        Action onDeprovisioning,
        Action onFailed,
        Action onInactive,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Provisioning) onProvisioning();
        else if (this == Deprovisioning) onDeprovisioning();
        else if (this == Failed) onFailed();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
