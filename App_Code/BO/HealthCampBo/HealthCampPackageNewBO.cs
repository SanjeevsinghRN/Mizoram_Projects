using System;

/// <summary>
/// Summary description for HealthCampPackageNewBO
/// </summary>
public class HealthCampPackageNewBO
{
    #region CONSTRUCTOR
    public HealthCampPackageNewBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion
    #region PRIVATE VARIABLE
    string _ENTITYCODE = string.Empty;
    string _PACKAGENAME = string.Empty;
    string _CAMPTYPE = string.Empty;
    string _SPECIALITYID = string.Empty;
    string _SPECIALITYNAME = string.Empty;
    double _TOTALPACKAGECHARGES = 0;
    string _PACKAGEDESCRIPTION = string.Empty;
    string _STATUS = string.Empty;
    string _CREATEDBY = string.Empty;
    string _OPTYPE = string.Empty;
    int _PACKAGEID = 0;
    #endregion

    #region PROPERTIES
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public string PACKAGENAME
    {
        get { return _PACKAGENAME; }
        set { _PACKAGENAME = value; }
    }
    public string CAMPTYPE
    {
        get { return _CAMPTYPE; }
        set { _CAMPTYPE = value; }
    }
    public string SPECIALITYID
    {
        get { return _SPECIALITYID; }
        set { _SPECIALITYID = value; }
    }
    public string SPECIALITYNAME
    {
        get { return _SPECIALITYNAME; }
        set { _SPECIALITYNAME = value; }
    }
    public double TOTALPACKAGECHARGES
    {
        get { return _TOTALPACKAGECHARGES; }
        set { _TOTALPACKAGECHARGES = value; }
    }
    public string PACKAGEDESCRIPTION
    {
        get { return _PACKAGEDESCRIPTION; }
        set { _PACKAGEDESCRIPTION = value; }
    }
    public string STATUS
    {
        get { return _STATUS; }
        set { _STATUS = value; }
    }
    public string CREATEDBY
    {
        get { return _CREATEDBY; }
        set { _CREATEDBY = value; }
    }
    public string OPTYPE
    {
        get { return _OPTYPE; }
        set { _OPTYPE = value; }
    }

    public int PACKAGEID
    {
        get { return _PACKAGEID; }
        set { _PACKAGEID = value; }
    }

    #endregion
}
