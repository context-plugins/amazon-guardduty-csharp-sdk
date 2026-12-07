using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Specifies the trigger type that started the malware scan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TriggerType>))]
public sealed class TriggerType : OpenStringEnum<TriggerType>
{
    private TriggerType(string value) : base(value)
    {
    }

    public static readonly TriggerType Backup = new("BACKUP");

    public static readonly TriggerType Guardduty = new("GUARDDUTY");

    public TResult Match<TResult>(Func<TResult> onBackup, Func<TResult> onGuardduty, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Backup => onBackup(),
            _ when this == Guardduty => onGuardduty(),
            _ => otherwise(Value)
        };

    public void Match(Action onBackup, Action onGuardduty, Action<string> otherwise)
    {
        if (this == Backup) onBackup();
        else if (this == Guardduty) onGuardduty();
        else otherwise(Value);
    }
}
