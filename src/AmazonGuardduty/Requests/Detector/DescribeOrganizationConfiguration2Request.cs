namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the DescribeOrganizationConfiguration2 operation.
/// </summary>
public sealed record DescribeOrganizationConfiguration2Request
{
    /// <summary>
    /// The detector ID of the delegated administrator for which you need to retrieve the information. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// You can use this parameter to indicate the maximum number of items that you want in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// You can use this parameter when paginating results. Set the value of this parameter to null on your first call to the list action. For subsequent calls to the action, fill nextToken in the request with the value of NextToken from the previous response to continue listing data.
    /// </summary>
    public string? NextToken { get; init; }
}
