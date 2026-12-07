using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatisticsType>))]
public sealed class StatisticsType : OpenStringEnum<StatisticsType>
{
    private StatisticsType(string value) : base(value)
    {
    }

    public static readonly StatisticsType CountByResourceType = new("COUNT_BY_RESOURCE_TYPE");

    public static readonly StatisticsType CountByCoverageStatus = new("COUNT_BY_COVERAGE_STATUS");

    public TResult Match<TResult>(Func<TResult> onCountByResourceType,
        Func<TResult> onCountByCoverageStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CountByResourceType => onCountByResourceType(),
            _ when this == CountByCoverageStatus => onCountByCoverageStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onCountByResourceType, Action onCountByCoverageStatus, Action<string> otherwise)
    {
        if (this == CountByResourceType) onCountByResourceType();
        else if (this == CountByCoverageStatus) onCountByCoverageStatus();
        else otherwise(Value);
    }
}
