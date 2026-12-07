using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Status indicating whether threats were found for a completed scan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanResultStatus>))]
public sealed class ScanResultStatus : OpenStringEnum<ScanResultStatus>
{
    private ScanResultStatus(string value) : base(value)
    {
    }

    public static readonly ScanResultStatus NoThreatsFound = new("NO_THREATS_FOUND");

    public static readonly ScanResultStatus ThreatsFound = new("THREATS_FOUND");

    public TResult Match<TResult>(Func<TResult> onNoThreatsFound,
        Func<TResult> onThreatsFound,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoThreatsFound => onNoThreatsFound(),
            _ when this == ThreatsFound => onThreatsFound(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoThreatsFound, Action onThreatsFound, Action<string> otherwise)
    {
        if (this == NoThreatsFound) onNoThreatsFound();
        else if (this == ThreatsFound) onThreatsFound();
        else otherwise(Value);
    }
}
