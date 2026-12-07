using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record InvestigationSortCriteria
{
    /// <summary>
    /// The attribute by which to sort investigations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeName")]
    public AttributeNameAmazonGuardDutyInvestigationApi? AttributeName { get; init; }

    /// <summary>
    /// The order in which the sorted results are to be displayed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderBy")]
    public OrderByAmazonGuardDutyInvestigationApi? OrderBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
