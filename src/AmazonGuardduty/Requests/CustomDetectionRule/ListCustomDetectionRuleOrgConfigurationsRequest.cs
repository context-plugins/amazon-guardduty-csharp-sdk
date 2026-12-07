using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Requests.CustomDetectionRule;

/// <summary>
/// The inputs of the ListCustomDetectionRuleOrgConfigurations operation.
/// </summary>
public sealed record ListCustomDetectionRuleOrgConfigurationsRequest
{
    /// <summary>
    /// The maximum number of results to return in a single page. Minimum value of 1, maximum value of 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A pagination token from a previous response. Use this token to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The configuration status to filter by.
    /// </summary>
    public StatusListCustomDetectionRuleOrgConfigurations? Status { get; init; }
}
