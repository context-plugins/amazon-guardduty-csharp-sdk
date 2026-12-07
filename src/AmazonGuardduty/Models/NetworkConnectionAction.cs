using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record NetworkConnectionAction
{
    /// <summary>
    /// Indicates whether EC2 blocked the network connection to your instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Blocked")]
    public bool? Blocked { get; init; }

    /// <summary>
    /// The network connection direction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionDirection")]
    public string? ConnectionDirection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalPortDetails")]
    public LocalPortDetails? LocalPortDetails { get; init; }

    /// <summary>
    /// The network connection protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public string? Protocol { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalIpDetails")]
    public LocalIpDetails? LocalIpDetails { get; init; }

    /// <summary>
    /// The EC2 instance's local elastic network interface utilized for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalNetworkInterface")]
    public string? LocalNetworkInterface { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteIpDetails")]
    public RemoteIpDetails? RemoteIpDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemotePortDetails")]
    public RemotePortDetails? RemotePortDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
