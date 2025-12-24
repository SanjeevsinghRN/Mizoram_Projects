using System;

/// <summary>
/// Summary description for PAYER_SPECIALCLAIMTYPE
/// </summary>
public class PAYER_SPECIALCLAIMTYPE
{
    #region CONSTRUCTOR
    public PAYER_SPECIALCLAIMTYPE()
	{
		//
		// TODO: Add constructor logic here
		//
	}
#endregion

    #region PRIVATE VARIABLE
    string vClaimTId = string.Empty;
    string vClaimType = string.Empty;
    string vEntityCode = string.Empty;
    string vUpdatedBy = string.Empty;
    string vNoPerPolicy = string.Empty;
    string vValuePerPolicy = string.Empty;
    string vNoPerMember = string.Empty;
    string vValuerPerMember = string.Empty;
    string vBtnType = string.Empty;
    #endregion

    #region PROPERTIES
    public string ClaimTId
    {
        get { return vClaimTId; }
        set { vClaimTId = value; }
    }
    public string ClaimType
    {
        get { return vClaimType; }
        set { vClaimType = value; }
    }
    public string EntityCode
    {
        get { return vEntityCode; }
        set { vEntityCode = value; }
    }
    public string UpdatedBy
    {
        get { return vUpdatedBy; }
        set { vUpdatedBy = value; }
    }
    public string NoPerPolicy
    {
        get { return vNoPerPolicy; }
        set { vNoPerPolicy = value; }
    }
    public string ValuePerPolicy
    {
        get { return vValuePerPolicy; }
        set { vValuePerPolicy = value; }
    }
    public string NoPerMember
    {
        get { return vNoPerMember; }
        set { vNoPerMember = value; }
    }
    public string ValuerPerMember
    {
        get { return vValuerPerMember; }
        set { vValuerPerMember = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }
    #endregion
}
