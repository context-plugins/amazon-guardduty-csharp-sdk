using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The format of the file that contains the trusted entity set.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatAmazonGuardDutyTrustedentitysetApi>))]
public sealed class FormatAmazonGuardDutyTrustedentitysetApi : OpenStringEnum<FormatAmazonGuardDutyTrustedentitysetApi>
{
    private FormatAmazonGuardDutyTrustedentitysetApi(string value) : base(value)
    {
    }

    public static readonly FormatAmazonGuardDutyTrustedentitysetApi Txt = new("TXT");

    public static readonly FormatAmazonGuardDutyTrustedentitysetApi Stix = new("STIX");

    public static readonly FormatAmazonGuardDutyTrustedentitysetApi OtxCsv = new("OTX_CSV");

    public static readonly FormatAmazonGuardDutyTrustedentitysetApi AlienVault = new("ALIEN_VAULT");

    public static readonly FormatAmazonGuardDutyTrustedentitysetApi ProofPoint = new("PROOF_POINT");

    public static readonly FormatAmazonGuardDutyTrustedentitysetApi FireEye = new("FIRE_EYE");

    public TResult Match<TResult>(Func<TResult> onTxt,
        Func<TResult> onStix,
        Func<TResult> onOtxCsv,
        Func<TResult> onAlienVault,
        Func<TResult> onProofPoint,
        Func<TResult> onFireEye,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Txt => onTxt(),
            _ when this == Stix => onStix(),
            _ when this == OtxCsv => onOtxCsv(),
            _ when this == AlienVault => onAlienVault(),
            _ when this == ProofPoint => onProofPoint(),
            _ when this == FireEye => onFireEye(),
            _ => otherwise(Value)
        };

    public void Match(Action onTxt,
        Action onStix,
        Action onOtxCsv,
        Action onAlienVault,
        Action onProofPoint,
        Action onFireEye,
        Action<string> otherwise)
    {
        if (this == Txt) onTxt();
        else if (this == Stix) onStix();
        else if (this == OtxCsv) onOtxCsv();
        else if (this == AlienVault) onAlienVault();
        else if (this == ProofPoint) onProofPoint();
        else if (this == FireEye) onFireEye();
        else otherwise(Value);
    }
}
