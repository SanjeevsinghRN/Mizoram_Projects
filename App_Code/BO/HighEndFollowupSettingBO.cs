using System;

/// <summary>
/// Summary description for HignEndDraftBO
/// </summary>
public class HighEndFollowupSettingBO
{
    #region CONSTRUCTOR
    public HighEndFollowupSettingBO()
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

    string _ACTIVE = string.Empty;
    string _CYCLE = string.Empty;
    string _REQUEST_AMOUNT_FOLLOWUP1 = string.Empty;
    string _REQUEST_AMOUNT_FOLLOWUP2 = string.Empty;
    string _REQUEST_AMOUNT_FOLLOWUP3 = string.Empty;
    string _REQUEST_AMOUNT_FOLLOWUP4 = string.Empty;
    string _DURATION_MONTHS_FOLLOWUP1 = string.Empty;
    string _DURATION_MONTHS_FOLLOWUP2 = string.Empty;
    string _DURATION_MONTHS_FOLLOWUP3 = string.Empty;
    string _DURATION_MONTHS_FOLLOWUP4 = string.Empty;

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

    public string ACTIVE
    {
        get { return _ACTIVE; }
        set { _ACTIVE = value; }
    }

    public string CYCLE
    {
        get { return _CYCLE; }
        set { _CYCLE = value; }
    }

    public string REQUEST_AMOUNT_FOLLOWUP1
    {
        get { return _REQUEST_AMOUNT_FOLLOWUP1; }
        set { _REQUEST_AMOUNT_FOLLOWUP1 = value; }
    }

    public string REQUEST_AMOUNT_FOLLOWUP2
    {
        get { return _REQUEST_AMOUNT_FOLLOWUP2; }
        set { _REQUEST_AMOUNT_FOLLOWUP2 = value; }
    }

    public string REQUEST_AMOUNT_FOLLOWUP3
    {
        get { return _REQUEST_AMOUNT_FOLLOWUP3; }
        set { _REQUEST_AMOUNT_FOLLOWUP3 = value; }
    }

    public string REQUEST_AMOUNT_FOLLOWUP4
    {
        get { return _REQUEST_AMOUNT_FOLLOWUP4; }
        set { _REQUEST_AMOUNT_FOLLOWUP4 = value; }
    }

    public string DURATION_MONTHS_FOLLOWUP1
    {
        get { return _DURATION_MONTHS_FOLLOWUP1; }
        set { _DURATION_MONTHS_FOLLOWUP1 = value; }
    }

    public string DURATION_MONTHS_FOLLOWUP2
    {
        get { return _DURATION_MONTHS_FOLLOWUP2; }
        set { _DURATION_MONTHS_FOLLOWUP2 = value; }
    }

    public string DURATION_MONTHS_FOLLOWUP3
    {
        get { return _DURATION_MONTHS_FOLLOWUP3; }
        set { _DURATION_MONTHS_FOLLOWUP3 = value; }
    }

    public string DURATION_MONTHS_FOLLOWUP4
    {
        get { return _DURATION_MONTHS_FOLLOWUP4; }
        set { _DURATION_MONTHS_FOLLOWUP4 = value; }
    }


    //End
    #endregion
}
