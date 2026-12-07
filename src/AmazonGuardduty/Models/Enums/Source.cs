using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The source that detected this threat.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Amazon = new("AMAZON");

    public static readonly Source Bitdefender = new("BITDEFENDER");

    public TResult Match<TResult>(Func<TResult> onAmazon,
        Func<TResult> onBitdefender,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Amazon => onAmazon(),
            _ when this == Bitdefender => onBitdefender(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazon, Action onBitdefender, Action<string> otherwise)
    {
        if (this == Amazon) onAmazon();
        else if (this == Bitdefender) onBitdefender();
        else otherwise(Value);
    }
}
