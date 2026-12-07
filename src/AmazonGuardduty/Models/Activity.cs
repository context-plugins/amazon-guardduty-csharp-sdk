using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Activity
{
    /// <summary>
    /// The type of the observed activity.
    /// </summary>
    [JsonPropertyName("Type")]
    public string Type { get; } = "API_CALL";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Api")]
    public ApiCall? Api { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
