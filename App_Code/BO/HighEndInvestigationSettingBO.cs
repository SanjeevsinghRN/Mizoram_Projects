using System;

/// <summary>
/// Summary description for HignEndDraftBO
/// </summary>
public class HighEndInvestigationSettingBO
{
    #region CONSTRUCTOR
    public HighEndInvestigationSettingBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE

    string _ENTITYCODE = string.Empty;
    string _PROCEDURENAME = string.Empty;
    string _CREATEDBY = string.Empty;

    string _DONOR = string.Empty;
    string _STAGE = string.Empty;
    string _BMT = string.Empty;
    string _TRANSPLANTTYPE = string.Empty;
    string _TRANSPLANTTYPE_NAME = string.Empty;
    string _COMMITTEE_PACKAGE_RATE = string.Empty;
    string _PROCEDURE_SHORTNAME = string.Empty;

    //End
    #endregion

    #region PROPERTIES

    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public string PROCEDURENAME
    {
        get { return _PROCEDURENAME; }
        set { _PROCEDURENAME = value; }
    }

    public string CREATEDBY
    {
        get { return _CREATEDBY; }
        set { _CREATEDBY = value; }
    }


    public string DONOR
    {
        get { return _DONOR; }
        set { _DONOR = value; }
    }

    public string STAGE
    {
        get { return _STAGE; }
        set { _STAGE = value; }
    }

    public string BMT
    {
        get { return _BMT; }
        set { _BMT = value; }
    }

    public string TRANSPLANTTYPE
    {
        get { return _TRANSPLANTTYPE; }
        set { _TRANSPLANTTYPE = value; }
    }

    public string TRANSPLANTTYPE_NAME
    {
        get { return _TRANSPLANTTYPE_NAME; }
        set { _TRANSPLANTTYPE_NAME = value; }
    }

    public string COMMITTEE_PACKAGE_RATE
    {
        get { return _COMMITTEE_PACKAGE_RATE; }
        set { _COMMITTEE_PACKAGE_RATE = value; }
    }

    public string PROCEDURE_SHORTNAME
    {
        get { return _PROCEDURE_SHORTNAME; }
        set { _PROCEDURE_SHORTNAME = value; }
    }
    //End
    #endregion
}
