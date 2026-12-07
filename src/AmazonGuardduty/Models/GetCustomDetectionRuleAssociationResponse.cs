using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record GetCustomDetectionRuleAssociationResponse
{
    [JsonPropertyName("RuleAssociation")]
    public required AssociationDetail RuleAssociation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags associated with the custom detection rule association resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCustomDetectionRuleAssociationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleAssociation.ValueEquals(other.RuleAssociation)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleAssociation);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
