using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record LambdaDetails
{
    /// <summary>
    /// Amazon Resource Name (ARN) of the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FunctionArn")]
    public string? FunctionArn { get; init; }

    /// <summary>
    /// Name of the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FunctionName")]
    public string? FunctionName { get; init; }

    /// <summary>
    /// Description of the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The timestamp when the Lambda function was last modified. This field is in the UTC date string format (2023-03-22T19:37:20.168Z).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedAt")]
    public DateTimeOffset? LastModifiedAt { get; init; }

    /// <summary>
    /// The revision ID of the Lambda function version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RevisionId")]
    public string? RevisionId { get; init; }

    /// <summary>
    /// The version of the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FunctionVersion")]
    public string? FunctionVersion { get; init; }

    /// <summary>
    /// The execution role of the Lambda function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Role")]
    public string? Role { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfig")]
    public VpcConfig? VpcConfig { get; init; }

    /// <summary>
    /// A list of tags attached to this resource, listed in the format of key:value pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FunctionArn.ValueEquals(other.FunctionArn)
            && FunctionName.ValueEquals(other.FunctionName)
            && Description.ValueEquals(other.Description)
            && LastModifiedAt.ValueEquals(other.LastModifiedAt)
            && RevisionId.ValueEquals(other.RevisionId)
            && FunctionVersion.ValueEquals(other.FunctionVersion)
            && Role.ValueEquals(other.Role)
            && VpcConfig.ValueEquals(other.VpcConfig)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FunctionArn);
        hash.AddValue(FunctionName);
        hash.AddValue(Description);
        hash.AddValue(LastModifiedAt);
        hash.AddValue(RevisionId);
        hash.AddValue(FunctionVersion);
        hash.AddValue(Role);
        hash.AddValue(VpcConfig);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
