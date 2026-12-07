using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates whether or not the public read access is allowed for an Amazon S3 bucket.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublicReadAccess>))]
public sealed class PublicReadAccess : OpenStringEnum<PublicReadAccess>
{
    private PublicReadAccess(string value) : base(value)
    {
    }

    public static readonly PublicReadAccess Blocked = new("BLOCKED");

    public static readonly PublicReadAccess Allowed = new("ALLOWED");

    public TResult Match<TResult>(Func<TResult> onBlocked, Func<TResult> onAllowed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blocked => onBlocked(),
            _ when this == Allowed => onAllowed(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlocked, Action onAllowed, Action<string> otherwise)
    {
        if (this == Blocked) onBlocked();
        else if (this == Allowed) onAllowed();
        else otherwise(Value);
    }
}
