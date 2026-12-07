using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The language used for the detection logic expression.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Language>))]
public sealed class Language : OpenStringEnum<Language>
{
    private Language(string value) : base(value)
    {
    }

    public static readonly Language Sql = new("SQL");

    public TResult Match<TResult>(Func<TResult> onSql, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sql => onSql(),
            _ => otherwise(Value)
        };

    public void Match(Action onSql, Action<string> otherwise)
    {
        if (this == Sql) onSql();
        else otherwise(Value);
    }
}
