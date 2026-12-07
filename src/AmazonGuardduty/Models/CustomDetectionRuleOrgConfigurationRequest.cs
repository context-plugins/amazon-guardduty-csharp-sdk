using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;
using AmazonGuardduty.Models.Enums;

namespace AmazonGuardduty.Models;

public record CustomDetectionRuleOrgConfigurationRequest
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
    /// The account IDs to include in the organization configuration. Mutually exclusive with ExcludeAccountIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAccountIds")]
    public IReadOnlyList<string>? IncludeAccountIds { get; init; }

    /// <summary>
    /// The account IDs to exclude from the organization configuration. Mutually exclusive with IncludeAccountIds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeAccountIds")]
    public IReadOnlyList<string>? ExcludeAccountIds { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than one time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomDetectionRuleOrgConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleId.ValueEquals(other.RuleId)
            && Mode.ValueEquals(other.Mode)
            && IncludeAccountIds.ValueEquals(other.IncludeAccountIds)
            && ExcludeAccountIds.ValueEquals(other.ExcludeAccountIds)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleId);
        hash.AddValue(Mode);
        hash.AddValue(IncludeAccountIds);
        hash.AddValue(ExcludeAccountIds);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
