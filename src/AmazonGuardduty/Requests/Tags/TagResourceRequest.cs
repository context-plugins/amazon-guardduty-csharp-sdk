using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the GuardDuty resource to apply a tag to.
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
