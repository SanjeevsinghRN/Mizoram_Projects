using System;

/// <summary>
/// Summary description for ID_Prefix_SuffixMasterBO
/// </summary>
public class ID_Prefix_SuffixMasterBO
{
    #region CONSTRUCTOR
    public ID_Prefix_SuffixMasterBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string vMEMBERIDPrefix = string.Empty;
    string vMEMBERIDSuffix = string.Empty;
    string vPreAuthAuthNOPrefix = string.Empty;
    string vPreAuthAuthNOSuffix = string.Empty;
    string vClaimAuthNOPrefix = string.Empty;
    string vClaimAuthNOSuffix = string.Empty;
    string vReImbursementAuthNOPrefix = string.Empty;
    string vReImbursementAuthNOSuffix = string.Empty;
    string vENTITYCODEPREFIX=string.Empty;
    string vENTITYCODESUFFIX = string.Empty;
       
    #endregion

    #region Propertiers
    public string MEMBERIDPrefix
    {
        get { return vMEMBERIDPrefix; }
        set { vMEMBERIDPrefix = value; }
    }
    public string MEMBERIDSuffix
    {
        get { return vMEMBERIDSuffix; }
        set { vMEMBERIDSuffix = value; }
    }
    public string PreAuthAuthNOPrefix
    {
        get { return vPreAuthAuthNOPrefix; }
        set { vPreAuthAuthNOPrefix = value; }
    }
    public string PreAuthAuthNOSuffix
    {
        get { return vPreAuthAuthNOSuffix; }
        set { vPreAuthAuthNOSuffix = value; }
    }
    public string ClaimAuthNOPrefix
    {
        get { return vClaimAuthNOPrefix; }
        set { vClaimAuthNOPrefix = value; }
    }
    public string ClaimAuthNOSuffix
    {
        get { return vClaimAuthNOSuffix; }
        set { vClaimAuthNOSuffix = value; }
    }
    public string ReImbursementAuthNOPrefix
    {
        get { return vReImbursementAuthNOPrefix; }
        set { vReImbursementAuthNOPrefix = value; }
    }
    public string ReImbursementAuthNOSuffix
    {
        get { return vReImbursementAuthNOSuffix; }
        set { vReImbursementAuthNOSuffix = value; }
    }
    public string ENTITYCODEPREFIX
    {
        get {return vENTITYCODEPREFIX;}
        set {vENTITYCODEPREFIX=value;}
    }
    public string ENTITYCODESUFFIX
    {
        get { return vENTITYCODESUFFIX; }
        set { vENTITYCODESUFFIX = value; }
    }
    #endregion
}

  