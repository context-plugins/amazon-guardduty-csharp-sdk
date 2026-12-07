namespace AmazonGuardduty.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the given GuardDuty resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
