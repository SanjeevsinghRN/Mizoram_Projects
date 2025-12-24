using System;


public class OPPatientInfoDetailsBO
{
    #region CONSTRUCTOR
    public OPPatientInfoDetailsBO()
	{

    }
    #endregion 

    #region PRIVATE VARIABLE
    String _REFNO = String.Empty;
	String _PR_NAME = String.Empty;
	String _PR_SEX = String.Empty;
	String _PR_TPA = String.Empty; 
	String _PR_TPAID = String.Empty; 
	String _PR_MOBILE = String.Empty; 
	String _PR_POLTYPE = String.Empty; 
	String _PR_POLNO = String.Empty; 
	String _USERID = String.Empty; 
	String _DATETIME1 = String.Empty; 
	String _PR_ADD = String.Empty; 
	String _PR_MAILID = String.Empty; 
	String _RELATION  = String.Empty; 
	String _TPACODE = String.Empty; 
	String _PR_AGE = String.Empty; 
	String _CITY = String.Empty; 
	String _COUNTRY = String.Empty; 
	String _POSTCODE = String.Empty; 
	String _TPAZONE = String.Empty; 
	String _PR_INSCOMP = String.Empty; 
	String _DATETIME_NEW = String.Empty; 
	String _DATE_REPORTING_NWH = String.Empty; 
	String _MARITAL_STATUS = String.Empty; 
	String _IS_CHILD = String.Empty; 
	String _DATE_OF_BIRTH = String.Empty; 
	String _REFERAL_TYPE = String.Empty; 
	String _DATE_OF_REFERAL = String.Empty; 
	String _REFERRER_REMARKS = String.Empty; 
	String _REFERRER_ID = String.Empty;
    String _REF_DOCTOR = String.Empty;
	String _DOCTORREGNO = String.Empty;
	String _REF_HOSPCODE = String.Empty;
	String _REF_HOSPCODE_LOC = String.Empty;
	String _REF_HOSPCODE_ADD = String.Empty;
    String _REF_HOSPCODE_PHNO = String.Empty;
    String _PATIENT_IP_NO = String.Empty;
    String _CARD_ISSUDEDATE = String.Empty;
    String _FAMILY_HEADNAME = String.Empty;
    int _EnrolmentType = 0; //Added by Nithya on 19/11/2014 - enrolment type
    //Added by Karthick Aadhar Card No on 19/01/2015
    string _AadharCardNo = string.Empty;
    string _AadharSeeding = string.Empty;
    int _PmjayFlag = 0; //Added by Nithya on 27/12/2018
    String _trnEventDate = String.Empty;
    string _cmchisType = string.Empty;
    #endregion 

    #region PROPERTY
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string PR_NAME
    {
        get { return _PR_NAME; }
        set { _PR_NAME = value; }
    }
    public string PR_SEX
    {
        get { return _PR_SEX; }
        set { _PR_SEX = value; }
    }
    public string PR_TPA
    {
        get { return _PR_TPA; }
        set { _PR_TPA = value; }
    }
    public string PR_TPAID
    {
        get { return _PR_TPAID; }
        set { _PR_TPAID = value; }
    }
    public string PR_MOBILE
    {
        get { return _PR_MOBILE; }
        set { _PR_MOBILE = value; }
    }
    public string PR_POLTYPE
    {
        get { return _PR_POLTYPE; }
        set { _PR_POLTYPE = value; }
    }
    public string PR_POLNO
    {
        get { return _PR_POLNO; }
        set { _PR_POLNO = value; }
    }
    public string USERID
    {
        get { return _USERID; }
        set { _USERID = value; }
    }
    public string DATETIME1
    {
        get { return _DATETIME1; }
        set { _DATETIME1 = value; }
    }
    public string PR_ADD
    {
        get { return _PR_ADD; }
        set { _PR_ADD = value; }
    }
    public string PR_MAILID
    {
        get { return _PR_MAILID; }
        set { _PR_MAILID = value; }
    }
    public string RELATION
    {
        get { return _RELATION; }
        set { _RELATION = value; }
    }
    public string TPACODE
    {
        get { return _TPACODE; }
        set { _TPACODE = value; }
    }
    public string PR_AGE
    {
        get { return _PR_AGE; }
        set { _PR_AGE = value; }
    }
    public string CITY
    {
        get { return _CITY; }
        set { _CITY = value; }
    }
    public string COUNTRY
    {
        get { return _COUNTRY; }
        set { _COUNTRY = value; }
    }
    public string POSTCODE
    {
        get { return _POSTCODE; }
        set { _POSTCODE = value; }
    }
    public string TPAZONE
    {
        get { return _TPAZONE; }
        set { _TPAZONE = value; }
    }
    public string PR_INSCOMP
    {
        get { return _PR_INSCOMP; }
        set { _PR_INSCOMP = value; }
    }
    public string DATETIME_NEW
    {
        get { return _DATETIME_NEW; }
        set { _DATETIME_NEW = value; }
    }
    public string DATE_REPORTING_NWH
    {
        get { return _DATE_REPORTING_NWH; }
        set { _DATE_REPORTING_NWH = value; }
    }
    public string MARITAL_STATUS
    {
        get { return _MARITAL_STATUS; }
        set { _MARITAL_STATUS = value; }
    }
    public string IS_CHILD
    {
        get { return _IS_CHILD; }
        set { _IS_CHILD = value; }
    }
    public string DATE_OF_BIRTH
    {
        get { return _DATE_OF_BIRTH; }
        set { _DATE_OF_BIRTH = value; }
    }
    public string REFERAL_TYPE
    {
        get { return _REFERAL_TYPE; }
        set { _REFERAL_TYPE = value; }
    }
    public string DATE_OF_REFERAL
    {
        get { return _DATE_OF_REFERAL; }
        set { _DATE_OF_REFERAL = value; }
    }
    public string REFERRER_REMARKS
    {
        get { return _REFERRER_REMARKS; }
        set { _REFERRER_REMARKS = value; }
    }
    public string REFERRER_ID
    {
        get { return _REFERRER_ID; }
        set { _REFERRER_ID = value; }
    }
    public string REF_DOCTOR
    {
        get { return _REF_DOCTOR; }
        set { _REF_DOCTOR = value; }
    }
    public string DOCTORREGNO
    {
        get { return _DOCTORREGNO; }
        set { _DOCTORREGNO = value; }
    }
    public string REF_HOSPCODE
    {
        get { return _REF_HOSPCODE; }
        set { _REF_HOSPCODE = value; }
    }
    public string REF_HOSPCODE_LOC
    {
        get { return _REF_HOSPCODE_LOC; }
        set { _REF_HOSPCODE_LOC = value; }
    }
    public string REF_HOSPCODE_ADD
    {
        get { return _REF_HOSPCODE_ADD; }
        set { _REF_HOSPCODE_ADD = value; }
    }
    public string REF_HOSPCODE_PHNO
    {
        get { return _REF_HOSPCODE_PHNO; }
        set { _REF_HOSPCODE_PHNO = value; }
    }
    public string PATIENT_IP_NO
    {
        get { return _PATIENT_IP_NO; }
        set { _PATIENT_IP_NO = value; }
    }
    public string CARD_ISSUDEDATE
    {
        get { return _CARD_ISSUDEDATE; }
        set { _CARD_ISSUDEDATE = value; }
    }
    public string FAMILY_HEADNAME
    {
        get { return _FAMILY_HEADNAME; }
        set { _FAMILY_HEADNAME = value; }
    }
    public int ENROLMENTTYPE
    {
        get { return _EnrolmentType; }
        set { _EnrolmentType = value; }
    }
    //Added by Karthick Aadhar Card No on 19/01/2015
    public string AADHARCARDNO
    {
        get { return _AadharCardNo; }
        set { _AadharCardNo = value; }
    }
    public string AADHAARSEEDING
    {
        get { return _AadharSeeding; }
        set { _AadharSeeding = value; }
    }
    public int PMJAYFLAG
    {
        get { return _PmjayFlag; }
        set { _PmjayFlag = value; }
    }

    public string trnEventDate
    {
        get { return _trnEventDate; }
        set { _trnEventDate = value; }
    }
    public string CMCHIS_TYPE
    {
        get { return _cmchisType; }
        set { _cmchisType = value; }
    }
    #endregion
}
