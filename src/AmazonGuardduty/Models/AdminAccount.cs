using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record AdminAccount
{
    /// <summary>
    /// The Amazon Web Services account ID for the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdminAccountId")]
    public string? AdminAccountId { get; init; }

    /// <summary>
    /// Indicates whether the account is enabled as the delegated administrator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdminStatus")]
    public AdminStatus? AdminStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
