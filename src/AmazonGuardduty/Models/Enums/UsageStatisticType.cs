using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The type of usage statistics to retrieve.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UsageStatisticType>))]
public sealed class UsageStatisticType : OpenStringEnum<UsageStatisticType>
{
    private UsageStatisticType(string value) : base(value)
    {
    }

    public static readonly UsageStatisticType SumByAccount = new("SUM_BY_ACCOUNT");

    public static readonly UsageStatisticType SumByDataSource = new("SUM_BY_DATA_SOURCE");

    public static readonly UsageStatisticType SumByResource = new("SUM_BY_RESOURCE");

    public static readonly UsageStatisticType TopResources = new("TOP_RESOURCES");

    public static readonly UsageStatisticType SumByFeatures = new("SUM_BY_FEATURES");

    public static readonly UsageStatisticType TopAccountsByFeature = new("TOP_ACCOUNTS_BY_FEATURE");

    public TResult Match<TResult>(Func<TResult> onSumByAccount,
        Func<TResult> onSumByDataSource,
        Func<TResult> onSumByResource,
        Func<TResult> onTopResources,
        Func<TResult> onSumByFeatures,
        Func<TResult> onTopAccountsByFeature,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SumByAccount => onSumByAccount(),
            _ when this == SumByDataSource => onSumByDataSource(),
            _ when this == SumByResource => onSumByResource(),
            _ when this == TopResources => onTopResources(),
            _ when this == SumByFeatures => onSumByFeatures(),
            _ when this == TopAccountsByFeature => onTopAccountsByFeature(),
            _ => otherwise(Value)
        };

    public void Match(Action onSumByAccount,
        Action onSumByDataSource,
        Action onSumByResource,
        Action onTopResources,
        Action onSumByFeatures,
        Action onTopAccountsByFeature,
        Action<string> otherwise)
    {
        if (this == SumByAccount) onSumByAccount();
        else if (this == SumByDataSource) onSumByDataSource();
        else if (this == SumByResource) onSumByResource();
        else if (this == TopResources) onTopResources();
        else if (this == SumByFeatures) onSumByFeatures();
        else if (this == TopAccountsByFeature) onTopAccountsByFeature();
        else otherwise(Value);
    }
}
