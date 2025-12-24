using System;

/// <summary>
/// Summary description for MasterCardType
/// </summary>
public class MasterCardType
{
	public MasterCardType()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    string vCardId = string.Empty;
    string vCardDesc = string.Empty;
    string vCardName = string.Empty;
    string vEntityCode = string.Empty;
    string vEntryBy = string.Empty;
    string vBtnType = string.Empty;

    #region PROPERTIES
    public string CardId
    {
        get { return vCardId; }
        set { vCardId = value; }
    }
    public string CardDesc
    {
        get { return vCardDesc; }
        set { vCardDesc = value; }
    }
    public string CardName
    {
        get { return vCardName; }
        set { vCardName = value; }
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
