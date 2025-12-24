using System;

/// <summary>
/// Summary description for Hcomm_BillPackageItemManageBO
/// </summary>
public class Hcomm_BillPackageItemManageBO
{
    #region CONSTRUCTOR
    public Hcomm_BillPackageItemManageBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion
    #region PRIVATE VARIABLE
    string _PACKAGEID = string.Empty;
    string _ITEMNAME = string.Empty;
    string _DESCRIPTION = string.Empty;
    double _ITEMCHARGE = 0;
    string _REMARKS = string.Empty;
    string _ENTRYBY = string.Empty;
    string _ENTITYCODE = string.Empty;
    string _OPTYPE = string.Empty;
    string _ITEMID = string.Empty;
    #endregion

    #region PROPERTIES
    public string PACKAGEID
    {
        get { return _PACKAGEID; }
        set { _PACKAGEID = value; }
    }
    public string ITEMNAME
    {
        get { return _ITEMNAME; }
        set { _ITEMNAME = value; }
    }
    public string DESCRIPTION
    {
        get { return _DESCRIPTION; }
        set { _DESCRIPTION = value; }
    }
    public double ITEMCHARGE
    {
        get { return _ITEMCHARGE; }
        set { _ITEMCHARGE = value; }
    }
    public string REMARKS
    {
        get { return _REMARKS; }
        set { _REMARKS = value; }
    }
    public string ENTRYBY
    {
        get { return _ENTRYBY; }
        set { _ENTRYBY = value; }
    }
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public string OPTYPE
    {
        get { return _OPTYPE; }
        set { _OPTYPE = value; }
    }
    public string ITEMID
    {
        get { return _ITEMID; }
        set { _ITEMID = value; }
    }
    
    #endregion
}
