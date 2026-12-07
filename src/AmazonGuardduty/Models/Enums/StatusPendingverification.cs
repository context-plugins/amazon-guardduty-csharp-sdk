using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The status of the publishing destination.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusPendingverification>))]
public sealed class StatusPendingverification : OpenStringEnum<StatusPendingverification>
{
    private StatusPendingverification(string value) : base(value)
    {
    }

    public static readonly StatusPendingverification PendingVerification = new("PENDING_VERIFICATION");

    public static readonly StatusPendingverification Publishing = new("PUBLISHING");

    public static readonly StatusPendingverification UnableToPublishFixDestinationProperty = new(
        "UNABLE_TO_PUBLISH_FIX_DESTINATION_PROPERTY");

    public static readonly StatusPendingverification Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onPendingVerification,
        Func<TResult> onPublishing,
        Func<TResult> onUnableToPublishFixDestinationProperty,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingVerification => onPendingVerification(),
            _ when this == Publishing => onPublishing(),
            _ when this == UnableToPublishFixDestinationProperty => onUnableToPublishFixDestinationProperty(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingVerification,
        Action onPublishing,
        Action onUnableToPublishFixDestinationProperty,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == PendingVerification) onPendingVerification();
        else if (this == Publishing) onPublishing();
        else if (this == UnableToPublishFixDestinationProperty) onUnableToPublishFixDestinationProperty();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
