using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Represents the status of the EKS cluster coverage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CoverageStatus>))]
public sealed class CoverageStatus : OpenStringEnum<CoverageStatus>
{
    private CoverageStatus(string value) : base(value)
    {
    }

    public static readonly CoverageStatus Healthy = new("HEALTHY");

    public static readonly CoverageStatus Unhealthy = new("UNHEALTHY");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnhealthy, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else otherwise(Value);
    }
}
