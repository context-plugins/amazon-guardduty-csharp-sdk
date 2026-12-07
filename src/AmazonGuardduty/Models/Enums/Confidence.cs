using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The confidence level that the content matched the filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Confidence>))]
public sealed class Confidence : OpenStringEnum<Confidence>
{
    private Confidence(string value) : base(value)
    {
    }

    public static readonly Confidence High = new("HIGH");

    public static readonly Confidence Medium = new("MEDIUM");

    public static readonly Confidence Low = new("LOW");

    public static readonly Confidence None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onHigh,
        Func<TResult> onMedium,
        Func<TResult> onLow,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == High => onHigh(),
            _ when this == Medium => onMedium(),
            _ when this == Low => onLow(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onHigh, Action onMedium, Action onLow, Action onNone, Action<string> otherwise)
    {
        if (this == High) onHigh();
        else if (this == Medium) onMedium();
        else if (this == Low) onLow();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
