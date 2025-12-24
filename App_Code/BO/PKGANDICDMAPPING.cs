using System;

/// <summary>
/// Summary description for PKGANDICDMAPPING
/// </summary>
public class PKGANDICDMAPPING
{
	public PKGANDICDMAPPING()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    string vENTITYCODE = string.Empty;
    string vPKGCODE = string.Empty;
    string vICDCODE = string.Empty;
    string vPCSCODE = string.Empty;

    #region PROPERTIES
    public string EntityCode
    {
        get { return vENTITYCODE; }
        set { vENTITYCODE = value; }
    }
    public string PkgCode
    {
        get { return vPKGCODE; }
        set { vPKGCODE = value; }
    }
    public string ICDCode
    {
        get { return vICDCODE; }
        set { vICDCODE = value; }
    }
    public string PCSCode
    {
        get { return vPCSCODE; }
        set { vPCSCODE = value; }
    }
    #endregion
}
