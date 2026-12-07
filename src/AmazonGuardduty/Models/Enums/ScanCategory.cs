using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The category of the malware scan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanCategory>))]
public sealed class ScanCategory : OpenStringEnum<ScanCategory>
{
    private ScanCategory(string value) : base(value)
    {
    }

    public static readonly ScanCategory FullScan = new("FULL_SCAN");

    public static readonly ScanCategory IncrementalScan = new("INCREMENTAL_SCAN");

    public TResult Match<TResult>(Func<TResult> onFullScan,
        Func<TResult> onIncrementalScan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullScan => onFullScan(),
            _ when this == IncrementalScan => onIncrementalScan(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullScan, Action onIncrementalScan, Action<string> otherwise)
    {
        if (this == FullScan) onFullScan();
        else if (this == IncrementalScan) onIncrementalScan();
        else otherwise(Value);
    }
}
