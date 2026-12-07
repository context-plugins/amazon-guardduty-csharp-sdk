using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ConditionAmazonGuardDutyDetectorApi
{
    /// <summary>
    /// Represents the equal condition to be applied to a single field when querying for findings. Max values: 50
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Eq")]
    public IReadOnlyList<string>? Eq { get; init; }

    /// <summary>
    /// Represents the not equal condition to be applied to a single field when querying for findings. Max values: 50
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Neq")]
    public IReadOnlyList<string>? Neq { get; init; }

    /// <summary>
    /// Represents a greater than condition to be applied to a single field when querying for findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gt")]
    public int? Gt { get; init; }

    /// <summary>
    /// Represents a greater than or equal condition to be applied to a single field when querying for findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gte")]
    public int? Gte { get; init; }

    /// <summary>
    /// Represents a less than condition to be applied to a single field when querying for findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lt")]
    public int? Lt { get; init; }

    /// <summary>
    /// Represents a less than or equal condition to be applied to a single field when querying for findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lte")]
    public int? Lte { get; init; }

    /// <summary>
    /// Represents an equal condition to be applied to a single field when querying for findings. Max values: 50
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Equals")]
    public IReadOnlyList<string>? EqualsValue { get; init; }

    /// <summary>
    /// Represents a not equal condition to be applied to a single field when querying for findings. Max values: 50
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotEquals")]
    public IReadOnlyList<string>? NotEquals { get; init; }

    /// <summary>
    /// Represents a greater than condition to be applied to a single field when querying for findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreaterThan")]
    public int? GreaterThan { get; init; }

    /// <summary>
    /// Represents a greater than or equal condition to be applied to a single field when querying for findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GreaterThanOrEqual")]
    public int? GreaterThanOrEqual { get; init; }

    /// <summary>
    /// Represents a less than condition to be applied to a single field when querying for findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LessThan")]
    public int? LessThan { get; init; }

    /// <summary>
    /// Represents a less than or equal condition to be applied to a single field when querying for findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LessThanOrEqual")]
    public int? LessThanOrEqual { get; init; }

    /// <summary>
    /// Represents the match condition to be applied to a single field when querying for findings. The matches condition is available only for create-filter and update-filter APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Matches")]
    public IReadOnlyList<string>? Matches { get; init; }

    /// <summary>
    /// Represents the not match condition to be applied to a single field when querying for findings. The not-matches condition is available only for create-filter and update-filter APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotMatches")]
    public IReadOnlyList<string>? NotMatches { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConditionAmazonGuardDutyDetectorApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Eq.ValueEquals(other.Eq)
            && Neq.ValueEquals(other.Neq)
            && Gt.ValueEquals(other.Gt)
            && Gte.ValueEquals(other.Gte)
            && Lt.ValueEquals(other.Lt)
            && Lte.ValueEquals(other.Lte)
            && EqualsValue.ValueEquals(other.EqualsValue)
            && NotEquals.ValueEquals(other.NotEquals)
            && GreaterThan.ValueEquals(other.GreaterThan)
            && GreaterThanOrEqual.ValueEquals(other.GreaterThanOrEqual)
            && LessThan.ValueEquals(other.LessThan)
            && LessThanOrEqual.ValueEquals(other.LessThanOrEqual)
            && Matches.ValueEquals(other.Matches)
            && NotMatches.ValueEquals(other.NotMatches)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Eq);
        hash.AddValue(Neq);
        hash.AddValue(Gt);
        hash.AddValue(Gte);
        hash.AddValue(Lt);
        hash.AddValue(Lte);
        hash.AddValue(EqualsValue);
        hash.AddValue(NotEquals);
        hash.AddValue(GreaterThan);
        hash.AddValue(GreaterThanOrEqual);
        hash.AddValue(LessThan);
        hash.AddValue(LessThanOrEqual);
        hash.AddValue(Matches);
        hash.AddValue(NotMatches);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
