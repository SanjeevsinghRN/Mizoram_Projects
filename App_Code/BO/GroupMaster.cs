using System;

/// <summary>
/// Summary description for GroupMaster
/// </summary>
public class GroupMaster
{
    #region CONSTRUCTOR
    public GroupMaster()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string vGroupId = string.Empty;
    string vGroupName = string.Empty;
    string vGroupDesc = string.Empty;
    string vEntryBy = string.Empty;
    string vEntityCode = string.Empty;
    string vBtnType = string.Empty;
    #endregion

    #region PROPERTIES
    public string GroupId
    {
        get { return vGroupId; }
        set { vGroupId = value; }
    }
    public string GroupName
    {
        get { return vGroupName; }
        set { vGroupName = value; }
    }
    public string GroupDesc
    {
        get { return vGroupDesc; }
        set { vGroupDesc = value; }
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
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }
    #endregion
}
