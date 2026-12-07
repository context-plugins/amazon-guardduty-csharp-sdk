namespace AmazonGuardduty.Requests.MemberApi;

/// <summary>
/// The inputs of the ListMembers2 operation.
/// </summary>
public sealed record ListMembers2Request
{
    /// <summary>
    /// The unique ID of the detector that is associated with the member. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// You can use this parameter to indicate the maximum number of items you want in the response. The default value is 50. The maximum value is 50.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// You can use this parameter when paginating results. Set the value of this parameter to null on your first call to the list action. For subsequent calls to the action, fill nextToken in the request with the value of NextToken from the previous response to continue listing data.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Specifies whether to only return associated members or to return all members (including members who haven't been invited yet or have been disassociated). Member accounts must have been previously associated with the GuardDuty administrator account using Create Members .
    /// </summary>
    public string? OnlyAssociated { get; init; }
}
