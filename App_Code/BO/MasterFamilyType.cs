using System;

/// <summary>
/// Summary description for MasterFamilyType
/// </summary>
public class MasterFamilyType
{
	public MasterFamilyType()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    string vFamilyId = string.Empty;
    string vFamilyDesc = string.Empty;
    string vFamilyName = string.Empty;
    string vEntityCode = string.Empty;
    string vEntryBy = string.Empty;
    string vBtnType = string.Empty;

    #region PROPERTIES
    public string FamilyId
    {
        get { return vFamilyId; }
        set { vFamilyId = value; }
    }
    public string FamilyDesc
    {
        get { return vFamilyDesc; }
        set { vFamilyDesc = value; }
    }
    public string FamilyName
    {
        get { return vFamilyName; }
        set { vFamilyName = value; }
    }
    public string EntityCode
    {
        get { return vEntityCode; }
        set { vEntityCode = value; }
    }
    public string EntryBy
    {
        get { return vEntryBy; }
        set { vEntryBy = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }
    #endregion
}
