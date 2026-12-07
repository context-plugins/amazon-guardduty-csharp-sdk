using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Specifies the scan type that invoked the malware scan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanType>))]
public sealed class ScanType : OpenStringEnum<ScanType>
{
    private ScanType(string value) : base(value)
    {
    }

    public static readonly ScanType GuarddutyInitiated = new("GUARDDUTY_INITIATED");

    public static readonly ScanType OnDemand = new("ON_DEMAND");

    public TResult Match<TResult>(Func<TResult> onGuarddutyInitiated,
        Func<TResult> onOnDemand,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GuarddutyInitiated => onGuarddutyInitiated(),
            _ when this == OnDemand => onOnDemand(),
            _ => otherwise(Value)
        };

    public void Match(Action onGuarddutyInitiated, Action onOnDemand, Action<string> otherwise)
    {
        if (this == GuarddutyInitiated) onGuarddutyInitiated();
        else if (this == OnDemand) onOnDemand();
        else otherwise(Value);
    }
}
