using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record NetworkGeoLocation
{
    /// <summary>
    /// The name of the city.
    /// </summary>
    [JsonPropertyName("City")]
    public required string City
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the country.
    /// </summary>
    [JsonPropertyName("Country")]
    public required string Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The latitude information of the endpoint location.
    /// </summary>
    [JsonPropertyName("Latitude")]
    public required double Latitude { get; init; }

    /// <summary>
    /// The longitude information of the endpoint location.
    /// </summary>
    [JsonPropertyName("Longitude")]
    public required double Longitude { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
