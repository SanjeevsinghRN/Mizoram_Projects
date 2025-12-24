using System;

/// <summary>
/// Summary description for MasterVillageType
/// </summary>
public class MasterVillageType
{
	public MasterVillageType()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    string vVillageId = string.Empty;
    string vVillageDesc = string.Empty;
    string vVillageName = string.Empty;
    string vEntityCode = string.Empty;
    string vEntryBy = string.Empty;
    string vBtnType = string.Empty;

    #region PROPERTIES
    public string VillageId
    {
        get { return vVillageId; }
        set { vVillageId = value; }
    }
    public string VillageDesc
    {
        get { return vVillageDesc; }
        set { vVillageDesc = value; }
    }
    public string VillageName
    {
        get { return vVillageName; }
        set { vVillageName = value; }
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
