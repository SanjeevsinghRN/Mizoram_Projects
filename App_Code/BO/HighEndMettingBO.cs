using System;

/// <summary>
/// Summary description for HignEndDraftBO
/// </summary>
public class HighEndMeetingBO
{
    #region CONSTRUCTOR
    public HighEndMeetingBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _COMMITTEE_MEETING_ID = string.Empty;
    string _LETTER_TYPE = string.Empty;
    string _FROM_ADDRESS = string.Empty;
    string _TO_ADDRESS = string.Empty;
    string _ROCNO = string.Empty;
    string _SUBJECT = string.Empty;
    string _REF = string.Empty;
    string _CONTENT = string.Empty;
    string _LETTER_GENERATED_BY = string.Empty;
    string _LETTER_GENERATED_DATE = string.Empty;
    string _ENTITYCODE = string.Empty;
    string _PROCEDURENAME = string.Empty;
    //End
    #endregion

    #region PROPERTIES
    public string COMMITTEE_MEETING_ID
    {
        get { return _COMMITTEE_MEETING_ID; }
        set { _COMMITTEE_MEETING_ID = value; }
    }

    public string LETTER_TYPE
    {
        get { return _LETTER_TYPE; }
        set { _LETTER_TYPE = value; }
    }

    public string FROM_ADDRESS
    {
        get { return _FROM_ADDRESS; }
        set { _FROM_ADDRESS = value; }
    }

    public string TO_ADDRESS
    {
        get { return _TO_ADDRESS; }
        set { _TO_ADDRESS = value; }
    }
    public string ROCNO
    {
        get { return _ROCNO; }
        set { _ROCNO = value; }
    }
    public string SUBJECT
    {
        get { return _SUBJECT; }
        set { _SUBJECT = value; }
    }
    public string REF
    {
        get { return _REF; }
        set { _REF = value; }
    }

    public string CONTENT
    {
        get { return _CONTENT; }
        set { _CONTENT = value; }
    }

    public string LETTER_GENERATED_BY
    {
        get { return _LETTER_GENERATED_BY; }
        set { _LETTER_GENERATED_BY = value; }
    }
    public string LETTER_GENERATED_DATE
    {
        get { return _LETTER_GENERATED_DATE; }
        set { _LETTER_GENERATED_DATE = value; }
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

    //End
    #endregion
}
