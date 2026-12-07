using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ModeVariantAqzxpl>))]
public sealed class ModeVariantAqzxpl : OpenStringEnum<ModeVariantAqzxpl>
{
    private ModeVariantAqzxpl(string value) : base(value)
    {
    }

    public static readonly ModeVariantAqzxpl Live = new("LIVE");

    public static readonly ModeVariantAqzxpl DryRun = new("DRY_RUN");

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
