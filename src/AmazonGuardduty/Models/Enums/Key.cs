using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// Specific indicator keys observed in the attack sequence. For description of the valid values for key, see Attack sequence finding details in the Amazon GuardDuty User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Key>))]
public sealed class Key : OpenStringEnum<Key>
{
    private Key(string value) : base(value)
    {
    }

    public static readonly Key SuspiciousUserAgent = new("SUSPICIOUS_USER_AGENT");

    public static readonly Key SuspiciousNetwork = new("SUSPICIOUS_NETWORK");

    public static readonly Key MaliciousIp = new("MALICIOUS_IP");

    public static readonly Key TorIp = new("TOR_IP");

    public static readonly Key AttackTactic = new("ATTACK_TACTIC");

    public static readonly Key HighRiskApi = new("HIGH_RISK_API");

    public static readonly Key AttackTechnique = new("ATTACK_TECHNIQUE");

    public static readonly Key UnusualApiForAccount = new("UNUSUAL_API_FOR_ACCOUNT");

    public static readonly Key UnusualAsnForAccount = new("UNUSUAL_ASN_FOR_ACCOUNT");

    public static readonly Key UnusualAsnForUser = new("UNUSUAL_ASN_FOR_USER");

    public static readonly Key SuspiciousProcess = new("SUSPICIOUS_PROCESS");

    public static readonly Key MaliciousDomain = new("MALICIOUS_DOMAIN");

    public static readonly Key MaliciousProcess = new("MALICIOUS_PROCESS");

    public static readonly Key CryptominingIp = new("CRYPTOMINING_IP");

    public static readonly Key CryptominingDomain = new("CRYPTOMINING_DOMAIN");

    public static readonly Key CryptominingProcess = new("CRYPTOMINING_PROCESS");

    public static readonly Key MaliciousFile = new("MALICIOUS_FILE");

    public static readonly Key Vulnerability = new("VULNERABILITY");

    public static readonly Key MaliciousPackage = new("MALICIOUS_PACKAGE");

    public static readonly Key Misconfiguration = new("MISCONFIGURATION");

    public static readonly Key Reachability = new("REACHABILITY");

    public static readonly Key SensitiveData = new("SENSITIVE_DATA");

    public TResult Match<TResult>(Func<TResult> onSuspiciousUserAgent,
        Func<TResult> onSuspiciousNetwork,
        Func<TResult> onMaliciousIp,
        Func<TResult> onTorIp,
        Func<TResult> onAttackTactic,
        Func<TResult> onHighRiskApi,
        Func<TResult> onAttackTechnique,
        Func<TResult> onUnusualApiForAccount,
        Func<TResult> onUnusualAsnForAccount,
        Func<TResult> onUnusualAsnForUser,
        Func<TResult> onSuspiciousProcess,
        Func<TResult> onMaliciousDomain,
        Func<TResult> onMaliciousProcess,
        Func<TResult> onCryptominingIp,
        Func<TResult> onCryptominingDomain,
        Func<TResult> onCryptominingProcess,
        Func<TResult> onMaliciousFile,
        Func<TResult> onVulnerability,
        Func<TResult> onMaliciousPackage,
        Func<TResult> onMisconfiguration,
        Func<TResult> onReachability,
        Func<TResult> onSensitiveData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SuspiciousUserAgent => onSuspiciousUserAgent(),
            _ when this == SuspiciousNetwork => onSuspiciousNetwork(),
            _ when this == MaliciousIp => onMaliciousIp(),
            _ when this == TorIp => onTorIp(),
            _ when this == AttackTactic => onAttackTactic(),
            _ when this == HighRiskApi => onHighRiskApi(),
            _ when this == AttackTechnique => onAttackTechnique(),
            _ when this == UnusualApiForAccount => onUnusualApiForAccount(),
            _ when this == UnusualAsnForAccount => onUnusualAsnForAccount(),
            _ when this == UnusualAsnForUser => onUnusualAsnForUser(),
            _ when this == SuspiciousProcess => onSuspiciousProcess(),
            _ when this == MaliciousDomain => onMaliciousDomain(),
            _ when this == MaliciousProcess => onMaliciousProcess(),
            _ when this == CryptominingIp => onCryptominingIp(),
            _ when this == CryptominingDomain => onCryptominingDomain(),
            _ when this == CryptominingProcess => onCryptominingProcess(),
            _ when this == MaliciousFile => onMaliciousFile(),
            _ when this == Vulnerability => onVulnerability(),
            _ when this == MaliciousPackage => onMaliciousPackage(),
            _ when this == Misconfiguration => onMisconfiguration(),
            _ when this == Reachability => onReachability(),
            _ when this == SensitiveData => onSensitiveData(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuspiciousUserAgent,
        Action onSuspiciousNetwork,
        Action onMaliciousIp,
        Action onTorIp,
        Action onAttackTactic,
        Action onHighRiskApi,
        Action onAttackTechnique,
        Action onUnusualApiForAccount,
        Action onUnusualAsnForAccount,
        Action onUnusualAsnForUser,
        Action onSuspiciousProcess,
        Action onMaliciousDomain,
        Action onMaliciousProcess,
        Action onCryptominingIp,
        Action onCryptominingDomain,
        Action onCryptominingProcess,
        Action onMaliciousFile,
        Action onVulnerability,
        Action onMaliciousPackage,
        Action onMisconfiguration,
        Action onReachability,
        Action onSensitiveData,
        Action<string> otherwise)
    {
        if (this == SuspiciousUserAgent) onSuspiciousUserAgent();
        else if (this == SuspiciousNetwork) onSuspiciousNetwork();
        else if (this == MaliciousIp) onMaliciousIp();
        else if (this == TorIp) onTorIp();
        else if (this == AttackTactic) onAttackTactic();
        else if (this == HighRiskApi) onHighRiskApi();
        else if (this == AttackTechnique) onAttackTechnique();
        else if (this == UnusualApiForAccount) onUnusualApiForAccount();
        else if (this == UnusualAsnForAccount) onUnusualAsnForAccount();
        else if (this == UnusualAsnForUser) onUnusualAsnForUser();
        else if (this == SuspiciousProcess) onSuspiciousProcess();
        else if (this == MaliciousDomain) onMaliciousDomain();
        else if (this == MaliciousProcess) onMaliciousProcess();
        else if (this == CryptominingIp) onCryptominingIp();
        else if (this == CryptominingDomain) onCryptominingDomain();
        else if (this == CryptominingProcess) onCryptominingProcess();
        else if (this == MaliciousFile) onMaliciousFile();
        else if (this == Vulnerability) onVulnerability();
        else if (this == MaliciousPackage) onMaliciousPackage();
        else if (this == Misconfiguration) onMisconfiguration();
        else if (this == Reachability) onReachability();
        else if (this == SensitiveData) onSensitiveData();
        else otherwise(Value);
    }
}
