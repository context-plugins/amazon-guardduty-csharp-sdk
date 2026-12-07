using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The current status of the Amazon EKS cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusEksCluster>))]
public sealed class StatusEksCluster : OpenStringEnum<StatusEksCluster>
{
    private StatusEksCluster(string value) : base(value)
    {
    }

    public static readonly StatusEksCluster Creating = new("CREATING");

    public static readonly StatusEksCluster Active = new("ACTIVE");

    public static readonly StatusEksCluster Deleting = new("DELETING");

    public static readonly StatusEksCluster Failed = new("FAILED");

    public static readonly StatusEksCluster Updating = new("UPDATING");

    public static readonly StatusEksCluster Pending = new("PENDING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onUpdating,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onDeleting,
        Action onFailed,
        Action onUpdating,
        Action onPending,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == Updating) onUpdating();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
