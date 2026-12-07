namespace AmazonGuardduty.Requests.Publishingdestination;

/// <summary>
/// The inputs of the ListPublishingDestinations2 operation.
/// </summary>
public sealed record ListPublishingDestinations2Request
{
    /// <summary>
    /// The detector ID for which you want to retrieve the publishing destination. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to use for paginating results that are returned in the response. Set the value of this parameter to null for the first request to a list action. For subsequent calls, use the NextToken value returned from the previous request to continue listing results after the first page.
    /// </summary>
    public string? NextToken { get; init; }
}
