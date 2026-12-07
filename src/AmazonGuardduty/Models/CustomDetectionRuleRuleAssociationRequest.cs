using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record CustomDetectionRuleRuleAssociationRequest
{
    /// <summary>
    /// The rule execution mode. Valid values: LIVE | DRY_RUN.
    /// </summary>
    [JsonPropertyName("Mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
