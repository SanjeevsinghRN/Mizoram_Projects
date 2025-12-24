using System;

/// <summary>
/// Summary description for RoomTypeMaster
/// </summary>
public class RoomTypeMaster
{
    #region CONSTRUCTOR
    public RoomTypeMaster()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string vEntityCode = string.Empty;
    string vRoomType = string.Empty;
    string vDesc = string.Empty;
    string vField2 = string.Empty;
    string vEntryBy = string.Empty;
    #endregion

    #region PROPERTIES
    public string EntityCode
    {
        get { return vEntityCode; }
        set { vEntityCode = value; }
    }
    public string RoomType
    {
        get { return vRoomType; }
        set { vRoomType = value; }
    }
    public string Desc
    {
        get { return vDesc; }
        set { vDesc = value; }
    }
    public string Field2
    {
        get { return vField2; }
        set { vField2 = value; }
    }
    public string EntryBy
    {
        get { return vEntryBy; }
        set { vEntryBy = value; }
    }
    #endregion
}
