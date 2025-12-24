using System;


/// <summary>
/// Summary description for PpnPolicySectionBo
/// </summary>
public class PpnPolicySectionBo
{
    #region CONSTRUCTOR
    public PpnPolicySectionBo()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string SectionId = string.Empty;
    string EntityCode = string.Empty;
    string SectionCode = string.Empty;
    string SectionDesc = string.Empty;
    #endregion

    #region PROPERTY

    public string SECTIONID
    {
        get { return SectionId; }
        set { SectionId = value; }
    }
    public string ENTITYCODE
    {
        get { return EntityCode; }
        set { EntityCode = value; }
    }
    public string SECTIONCODE
    {
        get { return SectionCode; }
        set { SectionCode = value; }
    }
    public string SECTIONDESC
    {
        get { return SectionDesc; }
        set { SectionDesc = value; }
    }
    #endregion
}
