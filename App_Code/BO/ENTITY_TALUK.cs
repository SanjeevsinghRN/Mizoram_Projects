using System;

/// <summary>
/// Summary description for ENTITY_TALUK
/// </summary>
public class ENTITY_TALUK
{
    #region CONSTRUCTOR
    public ENTITY_TALUK()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string vTalukId = string.Empty;
    string vTalukName = string.Empty;
    string vEntryBy = string.Empty;
    string vEntityCode = string.Empty;
    #endregion

    #region PROPERTIES
    public string TalukId
    {
        get { return vTalukId; }
        set { vTalukId = value; }
    }
    public string TalukName
    {
        get { return vTalukName; }
        set { vTalukName = value; }
    }
    public string EntryBy
    {
        get { return vEntryBy; }
        set { vEntryBy = value; }
    }
    public string EntityCode
    {
        get { return vEntityCode; }
        set { vEntityCode = value; }
    }
    #endregion
}
