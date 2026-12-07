using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Extensions;
using AmazonGuardduty.Core.Models;

namespace AmazonGuardduty.Models;

public record RuntimeContext
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifyingProcess")]
    public ProcessDetails? ModifyingProcess { get; init; }

    /// <summary>
    /// The timestamp at which the process modified the current process. The timestamp is in UTC date string format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifiedAt")]
    public DateTimeOffset? ModifiedAt { get; init; }

    /// <summary>
    /// The path to the script that was executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScriptPath")]
    public string? ScriptPath { get; init; }

    /// <summary>
    /// The path to the new library that was loaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LibraryPath")]
    public string? LibraryPath { get; init; }

    /// <summary>
    /// The value of the LD_PRELOAD environment variable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LdPreloadValue")]
    public string? LdPreloadValue { get; init; }

    /// <summary>
    /// The path to the docket socket that was accessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SocketPath")]
    public string? SocketPath { get; init; }

    /// <summary>
    /// The path to the leveraged runc implementation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuncBinaryPath")]
    public string? RuncBinaryPath { get; init; }

    /// <summary>
    /// The path in the container that modified the release agent file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleaseAgentPath")]
    public string? ReleaseAgentPath { get; init; }

    /// <summary>
    /// The path on the host that is mounted by the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MountSource")]
    public string? MountSource { get; init; }

    /// <summary>
    /// The path in the container that is mapped to the host directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MountTarget")]
    public string? MountTarget { get; init; }

    /// <summary>
    /// Represents the type of mounted fileSystem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileSystemType")]
    public string? FileSystemType { get; init; }

    /// <summary>
    /// Represents options that control the behavior of a runtime operation or action. For example, a filesystem mount operation may contain a read-only flag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Flags")]
    public IReadOnlyList<string>? Flags { get; init; }

    /// <summary>
    /// The name of the module loaded into the kernel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModuleName")]
    public string? ModuleName { get; init; }

    /// <summary>
    /// The path to the module loaded into the kernel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModuleFilePath")]
    public string? ModuleFilePath { get; init; }

    /// <summary>
    /// The SHA256 hash of the module.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModuleSha256")]
    public string? ModuleSha256 { get; init; }

    /// <summary>
    /// The path to the modified shell history file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShellHistoryFilePath")]
    public string? ShellHistoryFilePath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetProcess")]
    public ProcessDetails? TargetProcess { get; init; }

    /// <summary>
    /// Represents the communication protocol associated with the address. For example, the address family AF_INET is used for IP version of 4 protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressFamily")]
    public string? AddressFamily { get; init; }

    /// <summary>
    /// Specifies a particular protocol within the address family. Usually there is a single protocol in address families. For example, the address family AF_INET only has the IP protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IanaProtocolNumber")]
    public int? IanaProtocolNumber { get; init; }

    /// <summary>
    /// Specifies the Region of a process's address space such as stack and heap.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryRegions")]
    public IReadOnlyList<string>? MemoryRegions { get; init; }

    /// <summary>
    /// Name of the potentially suspicious tool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToolName")]
    public string? ToolName { get; init; }

    /// <summary>
    /// Category that the tool belongs to. Some of the examples are Backdoor Tool, Pentest Tool, Network Scanner, and Network Sniffer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToolCategory")]
    public string? ToolCategory { get; init; }

    /// <summary>
    /// Name of the security service that has been potentially disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// Example of the command line involved in the suspicious activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommandLineExample")]
    public string? CommandLineExample { get; init; }

    /// <summary>
    /// The suspicious file path for which the threat intelligence details were found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreatFilePath")]
    public string? ThreatFilePath { get; init; }

    /// <summary>
    /// Represents the type of file operation that triggered the finding, such as Write, Delete, Rename, Link, or Symlink.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileOperation")]
    public string? FileOperation { get; init; }

    /// <summary>
    /// The path of the sensitive file that was modified. Modification includes write, delete, rename, link, or symlink operations. This field is indexed for filtering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilePath")]
    public string? FilePath { get; init; }

    /// <summary>
    /// All file paths modified by the same process that triggered the finding, up to a maximum of 25 paths.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedFilePaths")]
    public IReadOnlyList<string>? RelatedFilePaths { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuntimeContext? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModifyingProcess.ValueEquals(other.ModifyingProcess)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && ScriptPath.ValueEquals(other.ScriptPath)
            && LibraryPath.ValueEquals(other.LibraryPath)
            && LdPreloadValue.ValueEquals(other.LdPreloadValue)
            && SocketPath.ValueEquals(other.SocketPath)
            && RuncBinaryPath.ValueEquals(other.RuncBinaryPath)
            && ReleaseAgentPath.ValueEquals(other.ReleaseAgentPath)
            && MountSource.ValueEquals(other.MountSource)
            && MountTarget.ValueEquals(other.MountTarget)
            && FileSystemType.ValueEquals(other.FileSystemType)
            && Flags.ValueEquals(other.Flags)
            && ModuleName.ValueEquals(other.ModuleName)
            && ModuleFilePath.ValueEquals(other.ModuleFilePath)
            && ModuleSha256.ValueEquals(other.ModuleSha256)
            && ShellHistoryFilePath.ValueEquals(other.ShellHistoryFilePath)
            && TargetProcess.ValueEquals(other.TargetProcess)
            && AddressFamily.ValueEquals(other.AddressFamily)
            && IanaProtocolNumber.ValueEquals(other.IanaProtocolNumber)
            && MemoryRegions.ValueEquals(other.MemoryRegions)
            && ToolName.ValueEquals(other.ToolName)
            && ToolCategory.ValueEquals(other.ToolCategory)
            && ServiceName.ValueEquals(other.ServiceName)
            && CommandLineExample.ValueEquals(other.CommandLineExample)
            && ThreatFilePath.ValueEquals(other.ThreatFilePath)
            && FileOperation.ValueEquals(other.FileOperation)
            && FilePath.ValueEquals(other.FilePath)
            && RelatedFilePaths.ValueEquals(other.RelatedFilePaths)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModifyingProcess);
        hash.AddValue(ModifiedAt);
        hash.AddValue(ScriptPath);
        hash.AddValue(LibraryPath);
        hash.AddValue(LdPreloadValue);
        hash.AddValue(SocketPath);
        hash.AddValue(RuncBinaryPath);
        hash.AddValue(ReleaseAgentPath);
        hash.AddValue(MountSource);
        hash.AddValue(MountTarget);
        hash.AddValue(FileSystemType);
        hash.AddValue(Flags);
        hash.AddValue(ModuleName);
        hash.AddValue(ModuleFilePath);
        hash.AddValue(ModuleSha256);
        hash.AddValue(ShellHistoryFilePath);
        hash.AddValue(TargetProcess);
        hash.AddValue(AddressFamily);
        hash.AddValue(IanaProtocolNumber);
        hash.AddValue(MemoryRegions);
        hash.AddValue(ToolName);
        hash.AddValue(ToolCategory);
        hash.AddValue(ServiceName);
        hash.AddValue(CommandLineExample);
        hash.AddValue(ThreatFilePath);
        hash.AddValue(FileOperation);
        hash.AddValue(FilePath);
        hash.AddValue(RelatedFilePaths);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
