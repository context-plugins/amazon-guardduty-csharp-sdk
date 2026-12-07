using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The format of the file that contains the ThreatIntelSet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatDetectorThreatintelsetRequest>))]
public sealed class FormatDetectorThreatintelsetRequest : OpenStringEnum<FormatDetectorThreatintelsetRequest>
{
    private FormatDetectorThreatintelsetRequest(string value) : base(value)
    {
    }

    public static readonly FormatDetectorThreatintelsetRequest Txt = new("TXT");

    public static readonly FormatDetectorThreatintelsetRequest Stix = new("STIX");

    public static readonly FormatDetectorThreatintelsetRequest OtxCsv = new("OTX_CSV");

    public static readonly FormatDetectorThreatintelsetRequest AlienVault = new("ALIEN_VAULT");

    public static readonly FormatDetectorThreatintelsetRequest ProofPoint = new("PROOF_POINT");

    public static readonly FormatDetectorThreatintelsetRequest FireEye = new("FIRE_EYE");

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
