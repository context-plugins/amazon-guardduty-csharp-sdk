using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Service
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionModel? Action { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Evidence")]
    public Evidence? Evidence { get; init; }

    /// <summary>
    /// Indicates whether this finding is archived.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Archived")]
    public bool? Archived { get; init; }

    /// <summary>
    /// The total count of the occurrences of this finding type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// The detector ID for the GuardDuty service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetectorId")]
    public string? DetectorId { get; init; }

    /// <summary>
    /// The first-seen timestamp of the activity that prompted GuardDuty to generate this finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventFirstSeen")]
    public string? EventFirstSeen { get; init; }

    /// <summary>
    /// The last-seen timestamp of the activity that prompted GuardDuty to generate this finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventLastSeen")]
    public string? EventLastSeen { get; init; }

    /// <summary>
    /// The resource role information for this finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceRole")]
    public string? ResourceRole { get; init; }

    /// <summary>
    /// The name of the Amazon Web Services service (GuardDuty) that generated a finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// Feedback that was submitted about the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserFeedback")]
    public string? UserFeedback { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInfo")]
    public ServiceAdditionalInfo? AdditionalInfo { get; init; }

    /// <summary>
    /// The name of the feature that generated a finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeatureName")]
    public string? FeatureName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsVolumeScanDetails")]
    public EbsVolumeScanDetails? EbsVolumeScanDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuntimeDetails")]
    public RuntimeDetails? RuntimeDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Detection")]
    public Detection? Detection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MalwareScanDetails")]
    public MalwareScanDetails? MalwareScanDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
