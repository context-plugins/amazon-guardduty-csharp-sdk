using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The order in which the sorted findings are to be displayed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderBy>))]
public sealed class OrderBy : OpenStringEnum<OrderBy>
{
    private OrderBy(string value) : base(value)
    {
    }

    public static readonly OrderBy Asc = new("ASC");

    public static readonly OrderBy Desc = new("DESC");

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
