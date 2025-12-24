using System;

/// <summary>
/// Summary description for HCScheduleBO
/// </summary>
public class NCDScheduleBO
{
    #region CONSTRUCTOR
    public NCDScheduleBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    String _REFNO = String.Empty;
    int _HID = 0;
    String _SUBMIT_STATUS =String.Empty ;
    DateTime _SUBMIT_TIME;
    String _SUBMIT_BY = String.Empty;
    String _PAYER_REMARKS = String.Empty;

    String _APPROVE_STATUS = String.Empty;
    DateTime _APPROVE_TIME;
    String _APPROVE_BY = String.Empty;
    String _PROVIDER_REMARKS = String.Empty;

    String _CURRENT_STATUS = String.Empty;

    String _PAYER_SCHEME_CODE = String.Empty;
    String _PAYER_CODE = String.Empty;    
    String _HOSPITAL_ZONE = String.Empty;
    String _HOSPITAL_CODE = String.Empty;

    String _HC_DISTRICT = String.Empty;
    String _HC_TALUK = String.Empty;
    String _HC_VILLAGE = String.Empty;
    String _HC_ADDRESS = String.Empty;
    
    String _HEALTH_CAMP_TYPE = String.Empty;    
    DateTime _HC_DATE_FROM;
    DateTime _HC_DATE_TO;
    String _UPLOAD_PLAN_DOC = String.Empty;    
    String _UPLOAD_PLAN_DOC_REMARKS = String.Empty;


	int _CA_CX_SCREENED  = 0;
	int _CA_BR_SCREENED  = 0;
	int _CA_CX_POSITIVE  = 0;
	int _CA_BR_POSITIVE  = 0;
    #endregion

    public string REFNO { get { return _REFNO; } set { _REFNO = value; } }
    public int  HID { get { return _HID; } set { _HID = value; } }
    public string SUBMIT_STATUS { get { return _SUBMIT_STATUS; } set { _SUBMIT_STATUS = value; } }
    public DateTime SUBMIT_TIME { get { return _SUBMIT_TIME; } set { _SUBMIT_TIME = value; } }
    public string SUBMIT_BY { get { return _SUBMIT_BY; } set { _SUBMIT_BY = value; } }
    public string PAYER_REMARKS { get { return _PAYER_REMARKS; } set { _PAYER_REMARKS = value; } }
       
    public string APPROVE_STATUS { get { return _APPROVE_STATUS; } set { _APPROVE_STATUS = value; } }
    public DateTime APPROVE_TIME { get { return _APPROVE_TIME; } set { _APPROVE_TIME = value; } }
    public string APPROVE_BY { get { return _APPROVE_BY; } set { _APPROVE_BY = value; } }
    public string PROVIDER_REMARKS { get { return _PROVIDER_REMARKS; } set { _PROVIDER_REMARKS = value; } }

    public string CURRENT_STATUS { get { return _CURRENT_STATUS; } set { _CURRENT_STATUS = value; } }

    public string PAYER_SCHEME_CODE { get { return _PAYER_SCHEME_CODE; } set { _PAYER_SCHEME_CODE = value; } }
    public string PAYER_CODE { get { return _PAYER_CODE; } set { _PAYER_CODE = value; } }
    public string HOSPITAL_ZONE { get { return _HOSPITAL_ZONE; } set { _HOSPITAL_ZONE = value; } }
    public string HOSPITAL_CODE { get { return _HOSPITAL_CODE; } set { _HOSPITAL_CODE = value; } }
    
    public string HC_DISTRICT { get { return _HC_DISTRICT; } set { _HC_DISTRICT = value; } }
    public string HC_TALUK { get { return _HC_TALUK; } set { _HC_TALUK = value; } }
    public string HC_VILLAGE { get { return _HC_VILLAGE; } set { _HC_VILLAGE = value; } }
    public string HC_ADDRESS { get { return _HC_ADDRESS; } set { _HC_ADDRESS = value; } }

    public string HEALTH_CAMP_TYPE { get { return _HEALTH_CAMP_TYPE; } set { _HEALTH_CAMP_TYPE = value; } }    
    public DateTime HC_DATE_FROM { get { return _HC_DATE_FROM; } set { _HC_DATE_FROM = value; } }
    public DateTime HC_DATE_TO { get { return _HC_DATE_TO; } set { _HC_DATE_TO = value; } }    
    public string UPLOAD_PLAN_DOC { get { return _UPLOAD_PLAN_DOC; } set { _UPLOAD_PLAN_DOC = value; } }    
    public string UPLOAD_PLAN_DOC_REMARKS { get { return _UPLOAD_PLAN_DOC_REMARKS; } set { _UPLOAD_PLAN_DOC_REMARKS = value; } }
    


    public int CA_CX_SCREENED { get { return _CA_CX_SCREENED; } set { _CA_CX_SCREENED = value; } }
    public int CA_BR_SCREENED { get { return _CA_BR_SCREENED; } set { _CA_BR_SCREENED = value; } }
    public int CA_CX_POSITIVE { get { return _CA_CX_POSITIVE; } set { _CA_CX_POSITIVE = value; } }
    public int CA_BR_POSITIVE { get { return _CA_BR_POSITIVE; } set { _CA_BR_POSITIVE = value; } }
 
}

