using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the CreatePublishingDestination operation.
/// </summary>
public sealed record CreatePublishingDestinationRequest
{
    /// <summary>
    /// The ID of the GuardDuty detector associated with the publishing destination. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    public DetectorPublishingDestinationRequest? Body { get; init; }
}
