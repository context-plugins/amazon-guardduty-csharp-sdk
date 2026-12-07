using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The rule execution mode. Valid values: LIVE | DRY_RUN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Live = new("LIVE");

    public static readonly Mode DryRun = new("DRY_RUN");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onDryRun, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == DryRun => onDryRun(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onDryRun, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == DryRun) onDryRun();
        else otherwise(Value);
    }
}
