using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates whether or not there is a setting that restricts access to the bucket with specified policies.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublicBucketRestrictBehavior>))]
public sealed class PublicBucketRestrictBehavior : OpenStringEnum<PublicBucketRestrictBehavior>
{
    private PublicBucketRestrictBehavior(string value) : base(value)
    {
    }

    public static readonly PublicBucketRestrictBehavior Restricted = new("RESTRICTED");

    public static readonly PublicBucketRestrictBehavior NotRestricted = new("NOT_RESTRICTED");

    public TResult Match<TResult>(Func<TResult> onRestricted,
        Func<TResult> onNotRestricted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Restricted => onRestricted(),
            _ when this == NotRestricted => onNotRestricted(),
            _ => otherwise(Value)
        };

    public void Match(Action onRestricted, Action onNotRestricted, Action<string> otherwise)
    {
        if (this == Restricted) onRestricted();
        else if (this == NotRestricted) onNotRestricted();
        else otherwise(Value);
    }
}
