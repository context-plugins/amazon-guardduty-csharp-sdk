using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Displays the findings statistics grouped by one of the listed valid values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupBy>))]
public sealed class GroupBy : OpenStringEnum<GroupBy>
{
    private GroupBy(string value) : base(value)
    {
    }

    public static readonly GroupBy Account = new("ACCOUNT");

    public static readonly GroupBy Date = new("DATE");

    public static readonly GroupBy FindingType = new("FINDING_TYPE");

    public static readonly GroupBy Resource = new("RESOURCE");

    public static readonly GroupBy Severity = new("SEVERITY");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onDate,
        Func<TResult> onFindingType,
        Func<TResult> onResource,
        Func<TResult> onSeverity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == Date => onDate(),
            _ when this == FindingType => onFindingType(),
            _ when this == Resource => onResource(),
            _ when this == Severity => onSeverity(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount,
        Action onDate,
        Action onFindingType,
        Action onResource,
        Action onSeverity,
        Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == Date) onDate();
        else if (this == FindingType) onFindingType();
        else if (this == Resource) onResource();
        else if (this == Severity) onSeverity();
        else otherwise(Value);
    }
}
