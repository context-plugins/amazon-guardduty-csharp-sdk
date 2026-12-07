using System.Collections.Generic;

namespace AmazonGuardduty.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the resource to remove tags from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys to remove from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
