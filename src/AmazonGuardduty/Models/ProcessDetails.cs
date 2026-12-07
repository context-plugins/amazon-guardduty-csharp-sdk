using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record ProcessDetails
{
    /// <summary>
    /// The name of the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The absolute path of the process executable file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutablePath")]
    public string? ExecutablePath { get; init; }

    /// <summary>
    /// The SHA256 hash of the process executable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutableSha256")]
    public string? ExecutableSha256 { get; init; }

    /// <summary>
    /// The ID of the child process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NamespacePid")]
    public int? NamespacePid { get; init; }

    /// <summary>
    /// The present working directory of the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pwd")]
    public string? Pwd { get; init; }

    /// <summary>
    /// The ID of the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pid")]
    public int? Pid { get; init; }

    /// <summary>
    /// The time when the process started. This is in UTC format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The unique ID assigned to the process by GuardDuty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Uuid")]
    public string? Uuid { get; init; }

    /// <summary>
    /// The unique ID of the parent process. This ID is assigned to the parent process by GuardDuty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParentUuid")]
    public string? ParentUuid { get; init; }

    /// <summary>
    /// The user that executed the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("User")]
    public string? User { get; init; }

    /// <summary>
    /// The unique ID of the user that executed the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserId")]
    public int? UserId { get; init; }

    /// <summary>
    /// The effective user ID of the user that executed the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Euid")]
    public int? Euid { get; init; }

    /// <summary>
    /// Information about the process's lineage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lineage")]
    public IReadOnlyList<LineageObject>? Lineage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProcessDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ExecutablePath.ValueEquals(other.ExecutablePath)
            && ExecutableSha256.ValueEquals(other.ExecutableSha256)
            && NamespacePid.ValueEquals(other.NamespacePid)
            && Pwd.ValueEquals(other.Pwd)
            && Pid.ValueEquals(other.Pid)
            && StartTime.ValueEquals(other.StartTime)
            && Uuid.ValueEquals(other.Uuid)
            && ParentUuid.ValueEquals(other.ParentUuid)
            && User.ValueEquals(other.User)
            && UserId.ValueEquals(other.UserId)
            && Euid.ValueEquals(other.Euid)
            && Lineage.ValueEquals(other.Lineage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ExecutablePath);
        hash.AddValue(ExecutableSha256);
        hash.AddValue(NamespacePid);
        hash.AddValue(Pwd);
        hash.AddValue(Pid);
        hash.AddValue(StartTime);
        hash.AddValue(Uuid);
        hash.AddValue(ParentUuid);
        hash.AddValue(User);
        hash.AddValue(UserId);
        hash.AddValue(Euid);
        hash.AddValue(Lineage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
