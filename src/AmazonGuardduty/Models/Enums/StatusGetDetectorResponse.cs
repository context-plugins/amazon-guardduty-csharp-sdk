using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The detector status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetDetectorResponse>))]
public sealed class StatusGetDetectorResponse : OpenStringEnum<StatusGetDetectorResponse>
{
    private StatusGetDetectorResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetDetectorResponse Enabled = new("ENABLED");

    public static readonly StatusGetDetectorResponse Disabled = new("DISABLED");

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
