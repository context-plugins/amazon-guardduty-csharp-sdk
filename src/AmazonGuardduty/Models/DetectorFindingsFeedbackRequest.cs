using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DetectorFindingsFeedbackRequest
{
    /// <summary>
    /// The IDs of the findings that you want to mark as useful or not useful.
    /// </summary>
    [JsonPropertyName("FindingIds")]
    public required IReadOnlyList<string> FindingIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The feedback for the finding.
    /// </summary>
    [JsonPropertyName("Feedback")]
    public required Feedback Feedback
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional feedback about the GuardDuty findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Comments")]
    public string? Comments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectorFindingsFeedbackRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingIds.ValueEquals(other.FindingIds)
            && Feedback.ValueEquals(other.Feedback)
            && Comments.ValueEquals(other.Comments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingIds);
        hash.AddValue(Feedback);
        hash.AddValue(Comments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
