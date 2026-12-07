using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Publishingdestination;

/// <summary>
/// The inputs of the UpdatePublishingDestination2 operation.
/// </summary>
public sealed record UpdatePublishingDestination2Request
{
    /// <summary>
    /// The ID of the detector associated with the publishing destinations to update. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The ID of the publishing destination to update.
    /// </summary>
    public required string DestinationId { get; init; }

    public DetectorPublishingDestinationRequestUpdatePublishingDestination? Body { get; init; }
}
