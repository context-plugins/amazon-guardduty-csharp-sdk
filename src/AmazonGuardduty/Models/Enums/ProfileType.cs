using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The type of behavior of the profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProfileType>))]
public sealed class ProfileType : OpenStringEnum<ProfileType>
{
    private ProfileType(string value) : base(value)
    {
    }

    public static readonly ProfileType Frequency = new("FREQUENCY");

    public static readonly ProfileType Volume = new("VOLUME");

    public TResult Match<TResult>(Func<TResult> onFrequency, Func<TResult> onVolume, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Frequency => onFrequency(),
            _ when this == Volume => onVolume(),
            _ => otherwise(Value)
        };

    public void Match(Action onFrequency, Action onVolume, Action<string> otherwise)
    {
        if (this == Frequency) onFrequency();
        else if (this == Volume) onVolume();
        else otherwise(Value);
    }
}
