using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Indicates whether the account is enabled as the delegated administrator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdminStatus>))]
public sealed class AdminStatus : OpenStringEnum<AdminStatus>
{
    private AdminStatus(string value) : base(value)
    {
    }

    public static readonly AdminStatus Enabled = new("ENABLED");

    public static readonly AdminStatus DisableInProgress = new("DISABLE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisableInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == DisableInProgress => onDisableInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisableInProgress, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == DisableInProgress) onDisableInProgress();
        else otherwise(Value);
    }
}
