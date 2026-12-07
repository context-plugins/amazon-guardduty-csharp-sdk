using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The execution mode of the organization configuration. Valid values: LIVE | DRY_RUN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeVariantIicjse>))]
public sealed class ModeVariantIicjse : OpenStringEnum<ModeVariantIicjse>
{
    private ModeVariantIicjse(string value) : base(value)
    {
    }

    public static readonly ModeVariantIicjse Live = new("LIVE");

    public static readonly ModeVariantIicjse DryRun = new("DRY_RUN");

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
