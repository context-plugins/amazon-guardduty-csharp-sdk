using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The frequency of the anomaly.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProfileSubtype>))]
public sealed class ProfileSubtype : OpenStringEnum<ProfileSubtype>
{
    private ProfileSubtype(string value) : base(value)
    {
    }

    public static readonly ProfileSubtype Frequent = new("FREQUENT");

    public static readonly ProfileSubtype Infrequent = new("INFREQUENT");

    public static readonly ProfileSubtype Unseen = new("UNSEEN");

    public static readonly ProfileSubtype Rare = new("RARE");

    public static readonly ProfileSubtype Count = new("COUNT");

    public static readonly ProfileSubtype Average = new("AVERAGE");

    public TResult Match<TResult>(Func<TResult> onFrequent,
        Func<TResult> onInfrequent,
        Func<TResult> onUnseen,
        Func<TResult> onRare,
        Func<TResult> onCount,
        Func<TResult> onAverage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Frequent => onFrequent(),
            _ when this == Infrequent => onInfrequent(),
            _ when this == Unseen => onUnseen(),
            _ when this == Rare => onRare(),
            _ when this == Count => onCount(),
            _ when this == Average => onAverage(),
            _ => otherwise(Value)
        };

    public void Match(Action onFrequent,
        Action onInfrequent,
        Action onUnseen,
        Action onRare,
        Action onCount,
        Action onAverage,
        Action<string> otherwise)
    {
        if (this == Frequent) onFrequent();
        else if (this == Infrequent) onInfrequent();
        else if (this == Unseen) onUnseen();
        else if (this == Rare) onRare();
        else if (this == Count) onCount();
        else if (this == Average) onAverage();
        else otherwise(Value);
    }
}
