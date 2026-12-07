using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Describes whether scanning EBS volumes is enabled as a data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEbsVolumesResult>))]
public sealed class StatusEbsVolumesResult : OpenStringEnum<StatusEbsVolumesResult>
{
    private StatusEbsVolumesResult(string value) : base(value)
    {
    }

    public static readonly StatusEbsVolumesResult Enabled = new("ENABLED");

    public static readonly StatusEbsVolumesResult Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
