using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record LoginAttribute
{
    /// <summary>
    /// Indicates the user name which attempted to log in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("User")]
    public string? User { get; init; }

    /// <summary>
    /// Indicates the application name used to attempt log in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Application")]
    public string? Application { get; init; }

    /// <summary>
    /// Represents the sum of failed (unsuccessful) login attempts made to establish a connection to the database instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedLoginAttempts")]
    public int? FailedLoginAttempts { get; init; }

    /// <summary>
    /// Represents the sum of successful connections (a correct combination of login attributes) made to the database instance by the actor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulLoginAttempts")]
    public int? SuccessfulLoginAttempts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
