using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// Summary description for CallCenterInsertBO
/// </summary>
public class CallCenterInsertBO
{
	public CallCenterInsertBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    private string _REFNO = string.Empty;
    private Int32 _HISTORY_ID = 0;
    private string _CALL_REGARDING = string.Empty;
    private string _CALLCENTER_CODE = string.Empty;    
    private string _COMPLAINT_DATE = string.Empty;    
    private string _COMPLAINANT_NAME = string.Empty;
    private Int64 _MOBILE_NO = 0;
    private string _LANDLINENO = string.Empty;
    private string _COMPLAIN_TYPE = string.Empty;
    private string _SOURCECOMPLAINT = string.Empty;
    private string _SOURCECOMPLAINT_REFNO = string.Empty;
    private string _HOSPITAL_ZONE = string.Empty;
    private string _TPA = string.Empty;
    private string _ISSUEDETAILS = string.Empty;
    private string _HOSP_TYPE = string.Empty;
    private string _RATIONCARD = string.Empty;
    private string _AADHAARNO = string.Empty;
    private string _URNNO = string.Empty;
    private string _OWNERSHIPTYPE = string.Empty;
    private string _PRIORITY = string.Empty;
    private string _HOSPCODE = string.Empty;
    private string _HOSPNAME = string.Empty;
    private string _PREAUTH_REFNO = string.Empty;
    private string _PATIENT_NAME = string.Empty;
    private string _PATIENT_ZONE = string.Empty;
    private string _ESCALATED_TO = string.Empty;    
    private string _COMPLAIN_STATUS = string.Empty; 
    private string _ACTION_TAKEN = string.Empty; 
    private string _COMMENTS = string.Empty;
    private string _USERROLE = string.Empty;
    private string _USERID = string.Empty;
    private string _UPLOADFILE1 = string.Empty;
    private string _UPLOADFILE2 = string.Empty;
    private string _UPLOADFILE3 = string.Empty;
    private string _EMAIL = string.Empty;
    private string _HOSP_ZONE_OTHERS = string.Empty;
    private string _PATIENT_ZONE_OTHERS = string.Empty;
    private Int64 _WORKSTATION_NO = 0;

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public Int32 HISTORY_ID
    {
        get { return _HISTORY_ID; }
        set { _HISTORY_ID = value; }
    }
    public string CALL_REGARDING
    {
        get { return _CALL_REGARDING; }
        set { _CALL_REGARDING = value; }
    }
    public string CALLCENTER_CODE
    {
        get { return _CALLCENTER_CODE; }
        set { _CALLCENTER_CODE = value; }
    }
    public string COMPLAINT_DATE
    {
        get { return _COMPLAINT_DATE; }
        set { _COMPLAINT_DATE = value; }
    }   
    public string COMPLAINANT_NAME
    {
        get { return _COMPLAINANT_NAME; }
        set { _COMPLAINANT_NAME = value; }
    }
    public Int64 MOBILE_NO
    {
        get { return _MOBILE_NO; }
        set { _MOBILE_NO = value; }
    }
    public string LANDLINENO
    {
        get { return _LANDLINENO; }
        set { _LANDLINENO = value; }
    }
    public string COMPLAIN_TYPE
    {
        get { return _COMPLAIN_TYPE; }
        set { _COMPLAIN_TYPE = value; }
    }
    public string SOURCECOMPLAINT
    {
        get { return _SOURCECOMPLAINT; }
        set { _SOURCECOMPLAINT = value; }
    }
    public string SOURCECOMPLAINT_REFNO
    {
        get { return _SOURCECOMPLAINT_REFNO; }
        set { _SOURCECOMPLAINT_REFNO = value; }
    }
    public string HOSPITAL_ZONE
    {
        get { return _HOSPITAL_ZONE; }
        set { _HOSPITAL_ZONE = value; }
    }
    public string TPA
    {
        get { return _TPA; }
        set { _TPA = value; }
    }
    public string ISSUEDETAILS
    {
        get { return _ISSUEDETAILS; }
        set { _ISSUEDETAILS = value; }
    }
    public string HOSP_TYPE
    {
        get { return _HOSP_TYPE; }
        set { _HOSP_TYPE = value; }
    }
    public string RATIONCARD
    {
        get { return _RATIONCARD; }
        set { _RATIONCARD = value; }
    }
    public string AADHAARNO
    {
        get { return _AADHAARNO; }
        set { _AADHAARNO = value; }
    }
    public string URNNO
    {
        get { return _URNNO; }
        set { _URNNO = value; }
    }
    public string OWNERSHIPTYPE
    {
        get { return _OWNERSHIPTYPE; }
        set { _OWNERSHIPTYPE = value; }
    }
    public string PRIORITY
    {
        get { return _PRIORITY; }
        set { _PRIORITY = value; }
    }
    public string HOSPCODE
    {
        get { return _HOSPCODE; }
        set { _HOSPCODE = value; }
    }
    public string HOSPNAME
    {
        get { return _HOSPNAME; }
        set { _HOSPNAME = value; }
    }
    public string PREAUTH_REFNO
    {
        get { return _PREAUTH_REFNO; }
        set { _PREAUTH_REFNO = value; }
    }
    public string PATIENT_NAME
    {
        get { return _PATIENT_NAME; }
        set { _PATIENT_NAME = value; }
    }
    public string PATIENT_ZONE
    {
        get { return _PATIENT_ZONE; }
        set { _PATIENT_ZONE = value; }
    }
    public string ESCALATED_TO
    {
        get { return _ESCALATED_TO; }
        set { _ESCALATED_TO = value; }
    }
    
    public string COMPLAIN_STATUS
    {
        get { return _COMPLAIN_STATUS; }
        set { _COMPLAIN_STATUS = value; }
    }
    public string ACTION_TAKEN
    {
        get { return _ACTION_TAKEN; }
        set { _ACTION_TAKEN = value; }
    }
    public string COMMENTS
    {
        get { return _COMMENTS; }
        set { _COMMENTS = value; }
    }
    public string USERROLE
    {
        get { return _USERROLE; }
        set { _USERROLE = value; }
    }
    public string USERID
    {
        get { return _USERID; }
        set { _USERID = value; }
    }
    public string UPLOADFILE1
    {
        get { return _UPLOADFILE1; }
        set { _UPLOADFILE1 = value; }
    }
    public string UPLOADFILE2
    {
        get { return _UPLOADFILE2; }
        set { _UPLOADFILE2 = value; }
    }
    public string UPLOADFILE3
    {
        get { return _UPLOADFILE3; }
        set { _UPLOADFILE3 = value; }
    }
    public string EMAIL
    {
        get { return _EMAIL; }
        set { _EMAIL = value; }
    }

    
    public string HOSP_ZONE_OTHERS
    {
        get { return _HOSP_ZONE_OTHERS; }
        set { _HOSP_ZONE_OTHERS = value; }
    }

    public string PATIENT_ZONE_OTHERS
    {
        get { return _PATIENT_ZONE_OTHERS; }
        set { _PATIENT_ZONE_OTHERS = value; }
    }
    public Int64 WORKSTATION_NO
    {
        get { return _WORKSTATION_NO; }
        set { _WORKSTATION_NO = value; }
    }
}