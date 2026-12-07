using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record AccessKeyDetails
{
    /// <summary>
    /// The access key ID of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessKeyId")]
    public string? AccessKeyId { get; init; }

    /// <summary>
    /// The principal ID of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrincipalId")]
    public string? PrincipalId { get; init; }

    /// <summary>
    /// The name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserName")]
    public string? UserName { get; init; }

    /// <summary>
    /// The type of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserType")]
    public string? UserType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
