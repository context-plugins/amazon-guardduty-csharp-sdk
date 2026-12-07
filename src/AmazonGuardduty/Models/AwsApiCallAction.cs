using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record AwsApiCallAction
{
    /// <summary>
    /// The Amazon Web Services API name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Api")]
    public string? Api { get; init; }

    /// <summary>
    /// The Amazon Web Services API caller type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CallerType")]
    public string? CallerType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainDetails")]
    public DomainDetails? DomainDetails { get; init; }

    /// <summary>
    /// The error code of the failed Amazon Web Services API action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// The agent through which the API request was made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserAgent")]
    public string? UserAgent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteIpDetails")]
    public RemoteIpDetails? RemoteIpDetails { get; init; }

    /// <summary>
    /// The Amazon Web Services service name whose API was invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteAccountDetails")]
    public RemoteAccountDetails? RemoteAccountDetails { get; init; }

    /// <summary>
    /// The details of the Amazon Web Services account that made the API call. This field identifies the resources that were affected by this API call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AffectedResources")]
    public IReadOnlyDictionary<string, string>? AffectedResources
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AwsApiCallAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Api.ValueEquals(other.Api)
            && CallerType.ValueEquals(other.CallerType)
            && DomainDetails.ValueEquals(other.DomainDetails)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && UserAgent.ValueEquals(other.UserAgent)
            && RemoteIpDetails.ValueEquals(other.RemoteIpDetails)
            && ServiceName.ValueEquals(other.ServiceName)
            && RemoteAccountDetails.ValueEquals(other.RemoteAccountDetails)
            && AffectedResources.ValueEquals(other.AffectedResources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Api);
        hash.AddValue(CallerType);
        hash.AddValue(DomainDetails);
        hash.AddValue(ErrorCode);
        hash.AddValue(UserAgent);
        hash.AddValue(RemoteIpDetails);
        hash.AddValue(ServiceName);
        hash.AddValue(RemoteAccountDetails);
        hash.AddValue(AffectedResources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
