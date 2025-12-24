using System;

/// <summary>
/// Summary description for HCScheduleBO
/// </summary>
public class HCScheduleBO
{
    #region CONSTRUCTOR
    public HCScheduleBO()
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
    String _SUBMIT_TIME = String.Empty;
    String _VALIDATOR_STATUS = String.Empty;
    String _VALIDATOR_REMARKS = String.Empty;
    String _VALIDATOR_TIME = String.Empty;
    String _VALIDATOR_BY = String.Empty;
    String _APPROVE_STATUS = String.Empty;
    String _APPROVE_REMARKS = String.Empty;
    String _APPROVE_TIME = String.Empty;
    String _APPROVE_BY = String.Empty;
    String _CURRENT_STATUS = String.Empty;
    String _PAYER_CODE = String.Empty;
    String _HOSPITAL_ZONE = String.Empty;
    String _HOSPITAL_CODE = String.Empty;
    String _HC_DISTRICT = String.Empty;
    String _HC_TALUK = String.Empty;
    String _HC_VILLAGE = String.Empty;
    String _HC_ADDRESS = String.Empty;
    String _HEALTH_CAMP_TYPE = String.Empty;
    String _CAMP_DR_NAME = String.Empty;
    String _CONTACT_NO = String.Empty;
    DateTime _HC_DATE_FROM;
    DateTime _HC_DATE_TO;
    DateTime _HC_TIME;
    DateTime _HC_ENDTIME;
    String _SPECIALITIES = String.Empty;
    String _UPLOAD_PLAN_DOC1 = String.Empty;
    String _UPLOAD_PLAN_DOC2 = String.Empty;
    String _UPLOAD_PLAN_DOC1_REMARKS = String.Empty;
    String _UPLOAD_PLAN_DOC2_REMARKS = String.Empty;
    String _PROVIDER_REMARKS = String.Empty;
    String _PAYER_REMARKS = String.Empty;
    String _CREATED_BY = String.Empty;
    String _CREATED_ON = String.Empty;
    string _Scheme= String.Empty;
    string _HCdate = String.Empty;
    string _HCtodate = String.Empty;
    bool _HCIndent = false;
    // Karthick NCD Update 14/02/2015
    int _DM_MALE_SCREENED = 0;
    int _DM_FEMALE_SCREENED = 0;
    int _DM_MALE_POSITIVE = 0;
    int _DM_FEMALE_POSITIVE = 0;
    int _HT_MALE_SCREENED = 0;
    int _HT_FEMALE_SCREENED = 0;
    int _HT_MALE_POSITIVE = 0;
    int _HT_FEMALE_POSITIVE = 0;
    #endregion

    #region PROPERTY
    // public string FIELDDOCID { get { return _FIELDDOCID; } set { _FIELDDOCID = value; } }
    #endregion
    public string REFNO { get { return _REFNO; } set { _REFNO = value; } }
    public int  HID { get { return _HID; } set { _HID = value; } }
    public string SUBMIT_STATUS { get { return _SUBMIT_STATUS; } set { _SUBMIT_STATUS = value; } }
    public string SUBMIT_TIME { get { return _SUBMIT_TIME; } set { _SUBMIT_TIME = value; } }
    public string VALIDATOR_STATUS { get { return _VALIDATOR_STATUS; } set { _VALIDATOR_STATUS = value; } }
    public string VALIDATOR_REMARKS { get { return _VALIDATOR_REMARKS; } set { _VALIDATOR_REMARKS = value; } }
    public string VALIDATOR_TIME { get { return _VALIDATOR_TIME; } set { _VALIDATOR_TIME = value; } }
    public string VALIDATOR_BY { get { return _VALIDATOR_BY; } set { _VALIDATOR_BY = value; } }
    public string APPROVE_STATUS { get { return _APPROVE_STATUS; } set { _APPROVE_STATUS = value; } }
    public string APPROVE_REMARKS { get { return _APPROVE_REMARKS; } set { _APPROVE_REMARKS = value; } }
    public string APPROVE_TIME { get { return _APPROVE_TIME; } set { _APPROVE_TIME = value; } }
    public string APPROVE_BY { get { return _APPROVE_BY; } set { _APPROVE_BY = value; } }
    public string CURRENT_STATUS { get { return _CURRENT_STATUS; } set { _CURRENT_STATUS = value; } }
    public string PAYER_CODE { get { return _PAYER_CODE; } set { _PAYER_CODE = value; } }
    public string HOSPITAL_ZONE { get { return _HOSPITAL_ZONE; } set { _HOSPITAL_ZONE = value; } }
    public string HOSPITAL_CODE { get { return _HOSPITAL_CODE; } set { _HOSPITAL_CODE = value; } }
    public string HC_DISTRICT { get { return _HC_DISTRICT; } set { _HC_DISTRICT = value; } }
    public string HC_TALUK { get { return _HC_TALUK; } set { _HC_TALUK = value; } }
    public string HC_VILLAGE { get { return _HC_VILLAGE; } set { _HC_VILLAGE = value; } }
    public string HC_ADDRESS { get { return _HC_ADDRESS; } set { _HC_ADDRESS = value; } }
    public string HEALTH_CAMP_TYPE { get { return _HEALTH_CAMP_TYPE; } set { _HEALTH_CAMP_TYPE = value; } }
    public string CAMP_DR_NAME { get { return _CAMP_DR_NAME; } set { _CAMP_DR_NAME = value; } }
    public string CONTACT_NO { get { return _CONTACT_NO; } set { _CONTACT_NO = value; } }
    public DateTime HC_DATE_FROM { get { return _HC_DATE_FROM; } set { _HC_DATE_FROM = value; } }
    public DateTime HC_DATE_TO { get { return _HC_DATE_TO; } set { _HC_DATE_TO = value; } }
    public DateTime HC_TIME { get { return _HC_TIME; } set { _HC_TIME = value; } }
    public DateTime HC_ENDTIME { get { return _HC_ENDTIME; } set { _HC_ENDTIME = value; } }
    public string SPECIALITIES { get { return _SPECIALITIES; } set { _SPECIALITIES = value; } }
    public string UPLOAD_PLAN_DOC1 { get { return _UPLOAD_PLAN_DOC1; } set { _UPLOAD_PLAN_DOC1 = value; } }
    public string UPLOAD_PLAN_DOC2 { get { return _UPLOAD_PLAN_DOC2; } set { _UPLOAD_PLAN_DOC2 = value; } }
    public string UPLOAD_PLAN_DOC1_REMARKS { get { return _UPLOAD_PLAN_DOC1_REMARKS; } set { _UPLOAD_PLAN_DOC1_REMARKS = value; } }
    public string UPLOAD_PLAN_DOC2_REMARKS { get { return _UPLOAD_PLAN_DOC2_REMARKS; } set { _UPLOAD_PLAN_DOC2_REMARKS = value; } }
    public string PROVIDER_REMARKS { get { return _PROVIDER_REMARKS; } set { _PROVIDER_REMARKS = value; } }
    public string PAYER_REMARKS { get { return _PAYER_REMARKS; } set { _PAYER_REMARKS = value; } }
    public string CREATED_BY { get { return _CREATED_BY; } set { _CREATED_BY = value; } }
    public string CREATED_ON { get { return _CREATED_ON; } set { _CREATED_ON = value; } }
    public string Scheme { get { return _Scheme; } set { _Scheme = value; } }
    public string HCdate { get { return _HCdate; } set { _HCdate = value; } }
    public string HCtodate { get { return _HCtodate; } set { _HCtodate = value; } }
    public bool HCIndent { get { return _HCIndent; } set { _HCIndent = value; } }
    // Karthick NCD Update 14/02/2015
    public int DM_MALE_SCREENED { get { return _DM_MALE_SCREENED; } set { _DM_MALE_SCREENED = value; } }
    public int DM_FEMALE_SCREENED { get { return _DM_FEMALE_SCREENED; } set { _DM_FEMALE_SCREENED = value; } }
    public int DM_MALE_POSITIVE { get { return _DM_MALE_POSITIVE; } set { _DM_MALE_POSITIVE = value; } }
    public int DM_FEMALE_POSITIVE { get { return _DM_FEMALE_POSITIVE; } set { _DM_FEMALE_POSITIVE = value; } }

    public int HT_MALE_SCREENED { get { return _HT_MALE_SCREENED; } set { _HT_MALE_SCREENED = value; } }
    public int HT_FEMALE_SCREENED { get { return _HT_FEMALE_SCREENED; } set { _HT_FEMALE_SCREENED = value; } }
    public int HT_MALE_POSITIVE { get { return _HT_MALE_POSITIVE; } set { _HT_MALE_POSITIVE = value; } }
    public int HT_FEMALE_POSITIVE { get { return _HT_FEMALE_POSITIVE; } set { _HT_FEMALE_POSITIVE = value; } }
}

