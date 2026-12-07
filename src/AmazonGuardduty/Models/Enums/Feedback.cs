using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The feedback for the finding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Feedback>))]
public sealed class Feedback : OpenStringEnum<Feedback>
{
    private Feedback(string value) : base(value)
    {
    }

    public static readonly Feedback Useful = new("USEFUL");

    public static readonly Feedback NotUseful = new("NOT_USEFUL");

    public TResult Match<TResult>(Func<TResult> onUseful, Func<TResult> onNotUseful, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Useful => onUseful(),
            _ when this == NotUseful => onNotUseful(),
            _ => otherwise(Value)
        };

    public void Match(Action onUseful, Action onNotUseful, Action<string> otherwise)
    {
        if (this == Useful) onUseful();
        else if (this == NotUseful) onNotUseful();
        else otherwise(Value);
    }
}
