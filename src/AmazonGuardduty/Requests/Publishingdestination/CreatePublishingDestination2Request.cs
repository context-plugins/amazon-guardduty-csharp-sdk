using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Publishingdestination;

/// <summary>
/// The inputs of the CreatePublishingDestination2 operation.
/// </summary>
public sealed record CreatePublishingDestination2Request
{
    /// <summary>
    /// The ID of the GuardDuty detector associated with the publishing destination. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorPublishingDestinationRequest? Body { get; init; }
}
