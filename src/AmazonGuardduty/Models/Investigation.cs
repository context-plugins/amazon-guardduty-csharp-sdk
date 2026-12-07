using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record Investigation
{
    /// <summary>
    /// The unique identifier of the investigation.
    /// </summary>
    [JsonPropertyName("InvestigationId")]
    public required string InvestigationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the investigation. Possible values are RUNNING, COMPLETED, and FAILED.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonGuardDutyInvestigationApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The natural-language prompt that initiated this investigation.
    /// </summary>
    [JsonPropertyName("TriggerPrompt")]
    public required string TriggerPrompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account that initiated the investigation.
    /// </summary>
    [JsonPropertyName("TriggeredBy")]
    public required string TriggeredBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata")]
    public InvestigationMetadata? Metadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cloud")]
    public CloudDetails? Cloud { get; init; }

    /// <summary>
    /// The assessed risk level of the investigated threat. Possible values are Info, Low, Medium, High, and Critical.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RiskLevel")]
    public RiskLevel? RiskLevel { get; init; }

    /// <summary>
    /// A human-readable description of the assessed risk.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Risk")]
    public string? Risk { get; init; }

    /// <summary>
    /// The confidence level of the investigation's assessment. Possible values are Unknown, Low, Medium, and High.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Confidence")]
    public ConfidenceAmazonGuardDutyInvestigationApi? Confidence { get; init; }

    /// <summary>
    /// A structured summary of the investigation findings, including affected resources, threat assessment, and recommended remediation steps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Summary")]
    public string? Summary { get; init; }

    /// <summary>
    /// The timestamp at which the investigation started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The timestamp at which the investigation completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Details about the error if the investigation status is FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Error")]
    public string? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
