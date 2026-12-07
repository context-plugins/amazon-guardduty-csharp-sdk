using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FindingStatisticType>))]
public sealed class FindingStatisticType : OpenStringEnum<FindingStatisticType>
{
    private FindingStatisticType(string value) : base(value)
    {
    }

    public static readonly FindingStatisticType CountBySeverity = new("COUNT_BY_SEVERITY");

    public TResult Match<TResult>(Func<TResult> onCountBySeverity, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CountBySeverity => onCountBySeverity(),
            _ => otherwise(Value)
        };

    public void Match(Action onCountBySeverity, Action<string> otherwise)
    {
        if (this == CountBySeverity) onCountBySeverity();
        else otherwise(Value);
    }
}
