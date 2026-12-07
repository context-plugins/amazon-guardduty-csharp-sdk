using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates whether or not there is a setting that ignores all public access control lists (ACLs) on the Amazon S3 bucket and the objects that it contains.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublicAclIgnoreBehavior>))]
public sealed class PublicAclIgnoreBehavior : OpenStringEnum<PublicAclIgnoreBehavior>
{
    private PublicAclIgnoreBehavior(string value) : base(value)
    {
    }

    public static readonly PublicAclIgnoreBehavior Ignored = new("IGNORED");

    public static readonly PublicAclIgnoreBehavior NotIgnored = new("NOT_IGNORED");

    public TResult Match<TResult>(Func<TResult> onIgnored,
        Func<TResult> onNotIgnored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ignored => onIgnored(),
            _ when this == NotIgnored => onNotIgnored(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnored, Action onNotIgnored, Action<string> otherwise)
    {
        if (this == Ignored) onIgnored();
        else if (this == NotIgnored) onNotIgnored();
        else otherwise(Value);
    }
}
