namespace AmazonGuardduty.Requests.Filter;

/// <summary>
/// The inputs of the DeleteFilter2 operation.
/// </summary>
public sealed record DeleteFilter2Request
{
    /// <summary>
    /// The unique ID of the detector that is associated with the filter. To find the detectorId in the current Region, see the Settings page in the GuardDuty console, or run the ListDetectors API.
    /// </summary>
    public required string DetectorId { get; init; }

    /// <summary>
    /// The name of the filter that you want to delete.
    /// </summary>
    public required string FilterName { get; init; }
}
