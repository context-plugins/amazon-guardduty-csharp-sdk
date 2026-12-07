using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record CreateInvestigationResponse
{
    /// <summary>
    /// The unique identifier of the newly created investigation.
    /// </summary>
    [JsonPropertyName("InvestigationId")]
    public required string InvestigationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
