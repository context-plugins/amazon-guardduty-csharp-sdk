using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The status of IPSet file that was uploaded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetIpSetResponse>))]
public sealed class StatusGetIpSetResponse : OpenStringEnum<StatusGetIpSetResponse>
{
    private StatusGetIpSetResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetIpSetResponse Inactive = new("INACTIVE");

    public static readonly StatusGetIpSetResponse Activating = new("ACTIVATING");

    public static readonly StatusGetIpSetResponse Active = new("ACTIVE");

    public static readonly StatusGetIpSetResponse Deactivating = new("DEACTIVATING");

    public static readonly StatusGetIpSetResponse Error = new("ERROR");

    public static readonly StatusGetIpSetResponse DeletePending = new("DELETE_PENDING");

    public static readonly StatusGetIpSetResponse Deleted = new("DELETED");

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
