using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The schema version used by the rule definition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Schema>))]
public sealed class Schema : OpenStringEnum<Schema>
{
    private Schema(string value) : base(value)
    {
    }

    public static readonly Schema CloudTrail = new("CloudTrail");

    public TResult Match<TResult>(Func<TResult> onCloudTrail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudTrail => onCloudTrail(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail, Action<string> otherwise)
    {
        if (this == CloudTrail) onCloudTrail();
        else otherwise(Value);
    }
}
