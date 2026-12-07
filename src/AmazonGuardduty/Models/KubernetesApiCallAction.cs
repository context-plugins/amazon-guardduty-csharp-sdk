using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record KubernetesApiCallAction
{
    /// <summary>
    /// The Kubernetes API request URI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestUri")]
    public string? RequestUri { get; init; }

    /// <summary>
    /// The Kubernetes API request HTTP verb.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Verb")]
    public string? Verb { get; init; }

    /// <summary>
    /// The resource component in the Kubernetes API call action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resource")]
    public string? Resource { get; init; }

    /// <summary>
    /// The name of the sub-resource in the Kubernetes API call action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subresource")]
    public string? Subresource { get; init; }

    /// <summary>
    /// The name of the namespace where the Kubernetes API call action takes place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// The name of the resource in the Kubernetes API call action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceName")]
    public string? ResourceName { get; init; }

    /// <summary>
    /// The IP of the Kubernetes API caller and the IPs of any proxies or load balancers between the caller and the API endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIps")]
    public IReadOnlyList<string>? SourceIps { get; init; }

    /// <summary>
    /// The user agent of the caller of the Kubernetes API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserAgent")]
    public string? UserAgent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteIpDetails")]
    public RemoteIpDetails? RemoteIpDetails { get; init; }

    /// <summary>
    /// The resulting HTTP response code of the Kubernetes API call action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusCode")]
    public int? StatusCode { get; init; }

    /// <summary>
    /// Parameters related to the Kubernetes API call action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public string? Parameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KubernetesApiCallAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequestUri.ValueEquals(other.RequestUri)
            && Verb.ValueEquals(other.Verb)
            && Resource.ValueEquals(other.Resource)
            && Subresource.ValueEquals(other.Subresource)
            && Namespace.ValueEquals(other.Namespace)
            && ResourceName.ValueEquals(other.ResourceName)
            && SourceIps.ValueEquals(other.SourceIps)
            && UserAgent.ValueEquals(other.UserAgent)
            && RemoteIpDetails.ValueEquals(other.RemoteIpDetails)
            && StatusCode.ValueEquals(other.StatusCode)
            && Parameters.ValueEquals(other.Parameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequestUri);
        hash.AddValue(Verb);
        hash.AddValue(Resource);
        hash.AddValue(Subresource);
        hash.AddValue(Namespace);
        hash.AddValue(ResourceName);
        hash.AddValue(SourceIps);
        hash.AddValue(UserAgent);
        hash.AddValue(RemoteIpDetails);
        hash.AddValue(StatusCode);
        hash.AddValue(Parameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
