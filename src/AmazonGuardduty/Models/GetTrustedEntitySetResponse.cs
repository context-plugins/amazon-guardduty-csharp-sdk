using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record GetTrustedEntitySetResponse
{
    /// <summary>
    /// The name of the threat entity set associated with the specified trustedEntitySetId.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the file that contains the trusted entity set.
    /// </summary>
    [JsonPropertyName("Format")]
    public required FormatAmazonGuardDutyTrustedentitysetApi Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URI of the file that contains the trusted entity set.
    /// </summary>
    [JsonPropertyName("Location")]
    public required string Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID that owns the Amazon S3 bucket specified in the location parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedBucketOwner")]
    public string? ExpectedBucketOwner { get; init; }

    /// <summary>
    /// The status of the associated trusted entity set.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonGuardDutyTrustedentitysetApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags associated with trusted entity set resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The timestamp when the associated trusted entity set was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the associated trusted entity set was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The error details when the status is shown as ERROR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorDetails")]
    public string? ErrorDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTrustedEntitySetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Format.ValueEquals(other.Format)
            && Location.ValueEquals(other.Location)
            && ExpectedBucketOwner.ValueEquals(other.ExpectedBucketOwner)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ErrorDetails.ValueEquals(other.ErrorDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Format);
        hash.AddValue(Location);
        hash.AddValue(ExpectedBucketOwner);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ErrorDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
