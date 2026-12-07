using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record Container
{
    /// <summary>
    /// The container runtime (such as, Docker or containerd) used to run the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerRuntime")]
    public string? ContainerRuntime { get; init; }

    /// <summary>
    /// Container ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// Container name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Image")]
    public string? Image { get; init; }

    /// <summary>
    /// Part of the image name before the last slash. For example, imagePrefix for public.ecr.aws/amazonlinux/amazonlinux:latest would be public.ecr.aws/amazonlinux. If the image name is relative and does not have a slash, this field is empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImagePrefix")]
    public string? ImagePrefix { get; init; }

    /// <summary>
    /// Container volume mounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeMounts")]
    public IReadOnlyList<VolumeMount>? VolumeMounts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityContext")]
    public SecurityContext? SecurityContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Container? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerRuntime.ValueEquals(other.ContainerRuntime)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Image.ValueEquals(other.Image)
            && ImagePrefix.ValueEquals(other.ImagePrefix)
            && VolumeMounts.ValueEquals(other.VolumeMounts)
            && SecurityContext.ValueEquals(other.SecurityContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerRuntime);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Image);
        hash.AddValue(ImagePrefix);
        hash.AddValue(VolumeMounts);
        hash.AddValue(SecurityContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
