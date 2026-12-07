namespace AmazonGuardduty.Requests.Publishingdestination;

/// <summary>
/// The inputs of the DescribePublishingDestination2 operation.
/// </summary>
public sealed record DescribePublishingDestination2Request
{
    /// <summary>
    /// The unique ID of the detector associated with the publishing destination to retrieve. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The ID of the publishing destination to retrieve.
    /// </summary>
    public required string DestinationId { get; init; }
}
