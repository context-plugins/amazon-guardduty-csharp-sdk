namespace AmazonGuardduty.Requests.Threatintelset;

/// <summary>
/// The inputs of the ListThreatIntelSets2 operation.
/// </summary>
public sealed record ListThreatIntelSets2Request
{
    /// <summary>
    /// The unique ID of the detector that is associated with the threatIntelSet. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// You can use this parameter to indicate the maximum number of items that you want in the response. The default value is 50. The maximum value is 50.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// You can use this parameter to paginate results in the response. Set the value of this parameter to null on your first call to the list action. For subsequent calls to the action, fill nextToken in the request with the value of NextToken from the previous response to continue listing data.
    /// </summary>
    public string? NextToken { get; init; }
}
