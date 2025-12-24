using System;

/// <summary>
/// Summary description for HignEndDraftBO
/// </summary>
public class MortalityMorbidityBO
{
    #region CONSTRUCTOR
    public MortalityMorbidityBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _Refno = string.Empty;
    string _HistoryId = string.Empty;
    string _Submitted_By = string.Empty;

    string _ScreeningStatus = string.Empty;
    string _CaseSheetDate = string.Empty;
    string _ScreeningRemarks = string.Empty;
    string _M_AND_M_Members = string.Empty;
    string _M_AND_M_Status = string.Empty;
    string _M_AND_M_Reason = string.Empty;
    string _M_and_M_Remarks = string.Empty;       

    //End
    #endregion

    #region PROPERTIES
    public string REFNO
    {
        get { return _Refno; }
        set { _Refno = value; }
    }

    public string HISTORYID
    {
        get { return _HistoryId; }
        set { _HistoryId = value; }
    }

    public string SUBMITTED_BY
    {
        get { return _Submitted_By; }
        set { _Submitted_By = value; }
    }

    public string SCREENING_STATUS
    {
        get { return _ScreeningStatus; }
        set { _ScreeningStatus = value; }
    }

    public string CASESHEETDATE
    {
        get { return _CaseSheetDate; }
        set { _CaseSheetDate = value; }
    }

    public string SCREENING_REMARKS
    {
        get { return _ScreeningRemarks; }
        set { _ScreeningRemarks = value; }
    }
    
    public string M_AND_M_MEMBERS
    {
        get { return _M_AND_M_Members; }
        set { _M_AND_M_Members = value; }
    }
    public string M_AND_M_STATUS
    {
        get { return _M_AND_M_Status; }
        set { _M_AND_M_Status = value; }
    }

    public string M_AND_M_REASON
    {
        get { return _M_AND_M_Reason; }
        set { _M_AND_M_Reason = value; }
    }

    public string M_and_M_REMARKS
    {
        get { return _M_and_M_Remarks; }
        set { _M_and_M_Remarks = value; }
    }

  

    //End
    #endregion
}
