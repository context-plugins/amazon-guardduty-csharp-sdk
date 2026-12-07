namespace AmazonGuardduty.Requests.Admin;

/// <summary>
/// The inputs of the ListOrganizationAdminAccounts operation.
/// </summary>
public sealed record ListOrganizationAdminAccountsRequest
{
    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to use for paginating results that are returned in the response. Set the value of this parameter to null for the first request to a list action. For subsequent calls, use the NextToken value returned from the previous request to continue listing results after the first page.
    /// </summary>
    public string? NextToken { get; init; }
}
