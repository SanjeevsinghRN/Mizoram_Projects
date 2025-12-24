using System;

/// <summary>
/// Summary description for HignEndDraftBO
/// </summary>
public class HighEndFollowupBO
{
    #region CONSTRUCTOR
    public HighEndFollowupBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _Highend_Refno = string.Empty;
    string _Refno = string.Empty;
    string _HistoryId = string.Empty;
    string _CurrentQuarter = string.Empty;
    string _tpaCode = string.Empty;

    string _visitDate_Q1 = string.Empty;
    string _requestedAmount_Q1 = string.Empty;
    string _dischargeType_Q1 = string.Empty;

    string _Uploadfile1_Q1 = string.Empty;
    string _Uploadfile2_Q1 = string.Empty;
    string _Uploadfile3_Q1 = string.Empty;
    string _Uploadfile4_Q1 = string.Empty;
    string _Uploadfile5_Q1 = string.Empty;

    string _Uploadfile1Remarks_Q1 = string.Empty;
    string _Uploadfile2Remarks_Q1 = string.Empty;
    string _Uploadfile3Remarks_Q1 = string.Empty;
    string _Uploadfile4Remarks_Q1 = string.Empty;
    string _Uploadfile5Remarks_Q1 = string.Empty;

    string _UploadVideofile1_Q1 = string.Empty;
    string _UploadVideofile2_Q1 = string.Empty;
    string _UploadVideofile1Remarks_Q1 = string.Empty;
    string _UploadVideofile2Remarks_Q1 = string.Empty;

    string _remarks_Q1 = string.Empty;

    string _submit_Status_Q1 = string.Empty;
    string _submitBy_Q1 = string.Empty;
    string _submitDate_Q1 = string.Empty;

    string _uiic_PM_Status_Q1 = string.Empty;
    string _uiic_PM_remarks_Q1 = string.Empty;
    string _uiic_PM_By_Q1 = string.Empty;
    string _uiic_PM_Date_Q1 = string.Empty;

    string _dcmo_Status_Q1 = string.Empty;
    string _dcmo_remarks_Q1 = string.Empty;
    string _dcmo_By_Q1 = string.Empty;
    string _dcmo_Date_Q1 = string.Empty;

    string _mo_Status_Q1 = string.Empty;
    string _mo_By_Q1 = string.Empty;
    string _mo_Date_Q1 = string.Empty;
    string _mo_remarks_Q1 = string.Empty;
    string _mo_approvedAmount_Q1 = string.Empty;
    string _mo_paymentReleasedDate_Q1 = string.Empty;

    string _commiteeRate = string.Empty;

    //End
    #endregion

    #region PROPERTIES  


    public string HIGHEND_REFNO
    {
        get { return _Highend_Refno; }
        set { _Highend_Refno = value; }
    }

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

    public string TPACODE
    {
        get { return _tpaCode; }
        set { _tpaCode = value; }
    }

    public string QUARTER1_VISIT_DATE
    {
        get { return _visitDate_Q1; }
        set { _visitDate_Q1 = value; }
    }

    public string QUARTER1_REQUESTED_AMOUNT
    {
        get { return _requestedAmount_Q1; }
        set { _requestedAmount_Q1 = value; }
    }

    public string QUARTER1_DISCHARGE_TYPE
    {
        get { return _dischargeType_Q1; }
        set { _dischargeType_Q1 = value; }
    }

    public string CURRENT_QUARTER
    {
        get { return _CurrentQuarter; }
        set { _CurrentQuarter = value; }
    }


    public string Q1_UPLOAD_FILE1
    {
        get { return _Uploadfile1_Q1; }
        set { _Uploadfile1_Q1 = value; }
    }
    public string Q1_UPLOAD_FILE2
    {
        get { return _Uploadfile2_Q1; }
        set { _Uploadfile2_Q1 = value; }
    }
    public string Q1_UPLOAD_FILE3
    {
        get { return _Uploadfile3_Q1; }
        set { _Uploadfile3_Q1 = value; }
    }
    public string Q1_UPLOAD_FILE4
    {
        get { return _Uploadfile4_Q1; }
        set { _Uploadfile4_Q1 = value; }
    }
    public string Q1_UPLOAD_FILE5
    {
        get { return _Uploadfile5_Q1; }
        set { _Uploadfile5_Q1 = value; }
    }

    public string Q1_UPLOAD_FILE1_REMARKS
    {
        get { return _Uploadfile1Remarks_Q1; }
        set { _Uploadfile1Remarks_Q1 = value; }
    }
    public string Q1_UPLOAD_FILE2_REMARKS
    {
        get { return _Uploadfile2Remarks_Q1; }
        set { _Uploadfile2Remarks_Q1 = value; }
    }
    public string Q1_UPLOAD_FILE3_REMARKS
    {
        get { return _Uploadfile3Remarks_Q1; }
        set { _Uploadfile3Remarks_Q1 = value; }
    }
    public string Q1_UPLOAD_FILE4_REMARKS
    {
        get { return _Uploadfile4Remarks_Q1; }
        set { _Uploadfile4Remarks_Q1 = value; }
    }
    public string Q1_UPLOAD_FILE5_REMARKS
    {
        get { return _Uploadfile5Remarks_Q1; }
        set { _Uploadfile5Remarks_Q1 = value; }
    }

    public string Q1_UPLOAD_VIDEDO1
    {
        get { return _UploadVideofile1_Q1; }
        set { _UploadVideofile1_Q1 = value; }
    }
    public string Q1_UPLOAD_VIDEDO2
    {
        get { return _UploadVideofile2_Q1; }
        set { _UploadVideofile2_Q1 = value; }
    }
    public string Q1_UPLOAD_VIDEDO1_REMARKS
    {
        get { return _UploadVideofile1Remarks_Q1; }
        set { _UploadVideofile1Remarks_Q1 = value; }
    }
    public string Q1_UPLOAD_VIDEDO2_REMARKS
    {
        get { return _UploadVideofile2Remarks_Q1; }
        set { _UploadVideofile2Remarks_Q1 = value; }
    }
    
    public string Q1_REMARKS
    {
        get { return _remarks_Q1; }
        set { _remarks_Q1 = value; }
    }

    public string Q1_SUBMITTED_STATUS
    {
        get { return _submit_Status_Q1; }
        set { _submit_Status_Q1 = value; }
    }

    public string Q1_SUBMITTED_DATE
    {
        get { return _submitDate_Q1; }
        set { _submitDate_Q1 = value; }
    }
    public string Q1_SUBMITTED_BY
    {
        get { return _submitBy_Q1; }
        set { _submitBy_Q1 = value; }
    }
    
    public string Q1_UIIC_PM_STATUS
    {
        get { return _uiic_PM_Status_Q1; }
        set { _uiic_PM_Status_Q1 = value; }
    }

    public string Q1_UIIC_PM_REMARKS
    {
        get { return _uiic_PM_remarks_Q1; }
        set { _uiic_PM_remarks_Q1 = value; }
    }
    
    public string Q1_UIIC_PM_DATE
    {
        get { return _uiic_PM_Date_Q1; }
        set { _uiic_PM_Date_Q1 = value; }
    }

    public string Q1_UIIC_PM_BY
    {
        get { return _uiic_PM_By_Q1; }
        set { _uiic_PM_By_Q1 = value; }
    }

    public string Q1_DCMO_STATUS
    {
        get { return _dcmo_Status_Q1; }
        set { _dcmo_Status_Q1 = value; }
    }

    public string Q1_DCMO_REMARKS
    {
        get { return _dcmo_remarks_Q1; }
        set { _dcmo_remarks_Q1 = value; }
    }

    public string Q1_DCMO_DATE
    {
        get { return _dcmo_Date_Q1; }
        set { _dcmo_Date_Q1 = value; }
    }

    public string Q1_DCMO_BY
    {
        get { return _dcmo_By_Q1; }
        set { _dcmo_By_Q1 = value; }
    }

    public string Q1_MO_STATUS
    {
        get { return _mo_Status_Q1; }
        set { _mo_Status_Q1 = value; }
    }

    public string Q1_MO_DATE
    {
        get { return _mo_Date_Q1; }
        set { _mo_Date_Q1 = value; }
    }

    public string Q1_MO_BY
    {
        get { return _mo_By_Q1; }
        set { _mo_By_Q1 = value; }
    }

    public string Q1_MO_REMARKS
    {
        get { return _mo_remarks_Q1; }
        set { _mo_remarks_Q1 = value; }
    }

    public string Q1_MO_APPROVED_AMOUNT
    {
        get { return _mo_approvedAmount_Q1; }
        set { _mo_approvedAmount_Q1 = value; }
    }

    public string Q1_MO_PAYMENT_RELEASED_DATE
    {
        get { return _mo_paymentReleasedDate_Q1; }
        set { _mo_paymentReleasedDate_Q1 = value; }
    }

    public string COMMITEERATE
    {
        get { return _commiteeRate; }
        set { _commiteeRate = value; }
    }

    //End
    #endregion
}
