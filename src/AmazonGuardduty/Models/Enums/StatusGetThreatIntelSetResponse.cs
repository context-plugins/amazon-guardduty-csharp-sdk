using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The status of threatIntelSet file uploaded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetThreatIntelSetResponse>))]
public sealed class StatusGetThreatIntelSetResponse : OpenStringEnum<StatusGetThreatIntelSetResponse>
{
    private StatusGetThreatIntelSetResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetThreatIntelSetResponse Inactive = new("INACTIVE");

    public static readonly StatusGetThreatIntelSetResponse Activating = new("ACTIVATING");

    public static readonly StatusGetThreatIntelSetResponse Active = new("ACTIVE");

    public static readonly StatusGetThreatIntelSetResponse Deactivating = new("DEACTIVATING");

    public static readonly StatusGetThreatIntelSetResponse Error = new("ERROR");

    public static readonly StatusGetThreatIntelSetResponse DeletePending = new("DELETE_PENDING");

    public static readonly StatusGetThreatIntelSetResponse Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onInactive,
        Func<TResult> onActivating,
        Func<TResult> onActive,
        Func<TResult> onDeactivating,
        Func<TResult> onError,
        Func<TResult> onDeletePending,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inactive => onInactive(),
            _ when this == Activating => onActivating(),
            _ when this == Active => onActive(),
            _ when this == Deactivating => onDeactivating(),
            _ when this == Error => onError(),
            _ when this == DeletePending => onDeletePending(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInactive,
        Action onActivating,
        Action onActive,
        Action onDeactivating,
        Action onError,
        Action onDeletePending,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Inactive) onInactive();
        else if (this == Activating) onActivating();
        else if (this == Active) onActive();
        else if (this == Deactivating) onDeactivating();
        else if (this == Error) onError();
        else if (this == DeletePending) onDeletePending();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
