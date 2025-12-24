using System;

/// <summary>
/// Summary description for HignEndDraftBO
/// </summary>
public class HighEndInvestigationBO
{
    #region CONSTRUCTOR
    public HighEndInvestigationBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE

    string _PATIENT_TYPE = string.Empty;

    string _ENTITYCODE = string.Empty;
    string _PROCEDURENAME = string.Empty;

    string _TESTNAME = string.Empty;
    string _ACTIVE = string.Empty;

    string _CREATEDBY = string.Empty;

    string _DISPLAYORDER = string.Empty;

    //End
    #endregion

    #region PROPERTIES

    public string PATIENT_TYPE
    {
        get { return _PATIENT_TYPE; }
        set { _PATIENT_TYPE = value; }
    }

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

    public string TESTNAME
    {
        get { return _TESTNAME; }
        set { _TESTNAME = value; }
    }

    public string ACTIVE
    {
        get { return _ACTIVE; }
        set { _ACTIVE = value; }
    }

    public string CREATEDBY
    {
        get { return _CREATEDBY; }
        set { _CREATEDBY = value; }
    }

    public string DISPLAYORDER
    {
        get { return _DISPLAYORDER; }
        set { _DISPLAYORDER = value; }
    }

    //End
    #endregion
}
