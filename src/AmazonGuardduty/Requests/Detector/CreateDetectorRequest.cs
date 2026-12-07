using AmazonGuardduty.Models;

namespace AmazonGuardduty.Requests.Detector;

/// <summary>
/// The inputs of the CreateDetector operation.
/// </summary>
public sealed record CreateDetectorRequest
{
    public DetectorRequest? Body { get; init; }
}
