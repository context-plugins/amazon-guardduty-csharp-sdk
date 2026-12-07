using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates whether or not there is a setting that allows public access to the Amazon S3 bucket policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublicPolicyAccess>))]
public sealed class PublicPolicyAccess : OpenStringEnum<PublicPolicyAccess>
{
    private PublicPolicyAccess(string value) : base(value)
    {
    }

    public static readonly PublicPolicyAccess Blocked = new("BLOCKED");

    public static readonly PublicPolicyAccess Allowed = new("ALLOWED");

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
