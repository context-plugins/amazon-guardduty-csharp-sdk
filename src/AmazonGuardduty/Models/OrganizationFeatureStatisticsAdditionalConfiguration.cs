using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record OrganizationFeatureStatisticsAdditionalConfiguration
{
    /// <summary>
    /// Name of the additional configuration within a feature.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public NameOrganizationFeatureStatisticsAdditionalConfiguration? Name { get; init; }

    /// <summary>
    /// Total number of accounts that have enabled the additional configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnabledAccountsCount")]
    public int? EnabledAccountsCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
