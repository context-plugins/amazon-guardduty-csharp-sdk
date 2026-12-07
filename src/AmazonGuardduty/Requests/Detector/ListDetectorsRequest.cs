namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the ListDetectors operation.
/// </summary>
public sealed record ListDetectorsRequest
{
    /// <summary>
    /// You can use this parameter to indicate the maximum number of items that you want in the response. The default value is 50. The maximum value is 50.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// You can use this parameter when paginating results. Set the value of this parameter to null on your first call to the list action. For subsequent calls to the action, fill nextToken in the request with the value of NextToken from the previous response to continue listing data.
    /// </summary>
    public string? NextToken { get; init; }
}
