using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// An enum value representing possible scan results.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanResult>))]
public sealed class ScanResult : OpenStringEnum<ScanResult>
{
    private ScanResult(string value) : base(value)
    {
    }

    public static readonly ScanResult Clean = new("CLEAN");

    public static readonly ScanResult Infected = new("INFECTED");

    public TResult Match<TResult>(Func<TResult> onClean, Func<TResult> onInfected, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Clean => onClean(),
            _ when this == Infected => onInfected(),
            _ => otherwise(Value)
        };

    public void Match(Action onClean, Action onInfected, Action<string> otherwise)
    {
        if (this == Clean) onClean();
        else if (this == Infected) onInfected();
        else otherwise(Value);
    }
}
