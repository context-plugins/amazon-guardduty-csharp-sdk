using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Specifies the action that is to be applied to the findings that match the filter. Default: NOOP
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionDetectorFilterRequest>))]
public sealed class ActionDetectorFilterRequest : OpenStringEnum<ActionDetectorFilterRequest>
{
    private ActionDetectorFilterRequest(string value) : base(value)
    {
    }

    public static readonly ActionDetectorFilterRequest Noop = new("NOOP");

    public static readonly ActionDetectorFilterRequest Archive = new("ARCHIVE");

    public TResult Match<TResult>(Func<TResult> onNoop, Func<TResult> onArchive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Noop => onNoop(),
            _ when this == Archive => onArchive(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoop, Action onArchive, Action<string> otherwise)
    {
        if (this == Noop) onNoop();
        else if (this == Archive) onArchive();
        else otherwise(Value);
    }
}
