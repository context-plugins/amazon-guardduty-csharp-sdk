using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Displays the sorted findings in the requested order. The default value of orderBy is DESC. You can use this parameter only with the groupBy parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderByDetectorFindingsStatisticsRequest>))]
public sealed class OrderByDetectorFindingsStatisticsRequest : OpenStringEnum<OrderByDetectorFindingsStatisticsRequest>
{
    private OrderByDetectorFindingsStatisticsRequest(string value) : base(value)
    {
    }

    public static readonly OrderByDetectorFindingsStatisticsRequest Asc = new("ASC");

    public static readonly OrderByDetectorFindingsStatisticsRequest Desc = new("DESC");

    public TResult Match<TResult>(Func<TResult> onAsc, Func<TResult> onDesc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
