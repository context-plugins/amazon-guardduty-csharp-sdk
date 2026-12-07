using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record DetectionRuleOrgConfiguration
{
    /// <summary>
    /// The unique identifier for the custom detection rule.
    /// </summary>
    [JsonPropertyName("RuleId")]
    public required string RuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The execution mode of the organization configuration. Valid values: LIVE | DRY_RUN.
    /// </summary>
    [JsonPropertyName("Mode")]
    public required ModeVariantIicjse Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The configuration status. Valid values: ACTIVE | PROCESSING | FAILED.
    /// </summary>
    [JsonPropertyName("Status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the current configuration status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// A list of member account IDs included in the organization configuration. Mutually exclusive with ExcludeAccountIds.
    /// </summary>
    [JsonPropertyName("IncludeAccountIds")]
    public required IReadOnlyList<string> IncludeAccountIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of member account IDs excluded from the organization configuration. Mutually exclusive with IncludeAccountIds.
    /// </summary>
    [JsonPropertyName("ExcludeAccountIds")]
    public required IReadOnlyList<string> ExcludeAccountIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the organization configuration was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the organization configuration was last updated.
    /// </summary>
    [JsonPropertyName("UpdatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The timestamp when the organization configuration expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiresAt")]
    public DateTimeOffset? ExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectionRuleOrgConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleId.ValueEquals(other.RuleId)
            && Mode.ValueEquals(other.Mode)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && IncludeAccountIds.ValueEquals(other.IncludeAccountIds)
            && ExcludeAccountIds.ValueEquals(other.ExcludeAccountIds)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ExpiresAt.ValueEquals(other.ExpiresAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleId);
        hash.AddValue(Mode);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(IncludeAccountIds);
        hash.AddValue(ExcludeAccountIds);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ExpiresAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
