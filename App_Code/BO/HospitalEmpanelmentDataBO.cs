using System;
using System.Web;

/// <summary>
/// Summary description for HospitalEmpanelmentDataBO
/// </summary>
public class HospitalEmpanelmentDataBO
{
    #region CONSTRUCTOR
    public HospitalEmpanelmentDataBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE

    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _PROVIDER_STATUS = string.Empty;
    private string _PROVIDER_SUBMIT_TIME = string.Empty;

    private string _VALIDATOR_STATUS = string.Empty;
    private string _VALIDATOR_REMARKS = string.Empty;
    private string _VALIDATOR_TIME = string.Empty;
    private string _VALIDATOR_BY = string.Empty;

    private string _APPROVE_STATUS = string.Empty;
    private string _APPROVE_REMARKS = string.Empty;
    private string _APPROVE_TIME = string.Empty;
    private string _APPROVE_BY = string.Empty;

    private string _PAYER_CODE = string.Empty;
    private string _PAYER_SCHEME = string.Empty;
    private string _PROVIDER_ENTITY_NAME = string.Empty;
    private string _PROVIDER_OWNERSHIP = string.Empty;

    private Boolean _IS_PROVIDER_NEW;
    private string _PROVIDER_TYPE = string.Empty;
    private string _ADDRESS = string.Empty;
    private string _CITY = string.Empty;

    private string _PINCODE = string.Empty;
    private string _DISTRICT = string.Empty;
    private string _LANDMARK = string.Empty;
    private string _STATE = string.Empty;

    private string _COUNTRY = string.Empty;
    private string _TELEPHONE = string.Empty;
    private string _MOBILE = string.Empty;
    private string _FAX = string.Empty;

    private string _EMAIL = string.Empty;
    private string _ALTERNATE_CONTACT_NO = string.Empty;
    private string _ALTERNATE_EMAIL = string.Empty;
    private string _ALTERNATE_COM_ADDRESS = string.Empty;

    private string _WEB_ADDRESS = string.Empty;
    private string _MD_NAME = string.Empty;
    private string _MD_MOBILE = string.Empty;
    private string _MD_EMAIL = string.Empty;

    private string _MD_FAX = string.Empty;
    private string _REGISTRATION_NO = string.Empty;
    private string _REGISTRATION_DATE = string.Empty;
    private string _EXPIRY_DATE = string.Empty;

    private string _REGISTRATION_DOC = string.Empty;
    private string _DECLERATION_FORM = string.Empty;
    private string _HOSPITAL_PHOTO = string.Empty;
    private string _PAN_TYPE = string.Empty;

    private string _PAN_NO = string.Empty;
    private string _TAN_NO = string.Empty;
    private string _SERVICE_TAX_REG_NO = string.Empty;
    private string _NAME_ON_PAN_CARD = string.Empty;

    private string _FATHER_PROMOTER_NAME = string.Empty;
    private string _DATE_OF_INCORPORATION = string.Empty;
    private string _SCANNED_FILE = string.Empty;
    private string _TAX_EXEMPT = string.Empty;

    private Decimal _TDS_PERCENT = 0;
    private string _EXEMPT_FROM_DATE = string.Empty;
    private string _EXEMPT_TO_DATE = string.Empty;
    private string _TAX_EXEMPT_REASON = string.Empty;

    private string _SERVICE_TAX_REG_FROM = string.Empty;
    private string _SERVICE_TAX_REG_TO = string.Empty;
    private string _TAX_EXEMPT_CERT = string.Empty;
    private string _TAN_CERTIFICATE = string.Empty;

    private string _SERVICE_TAX_CERT = string.Empty;
    private string _PROVIDER_BANK = string.Empty;
    private string _PROVIDER_BANK_BRANCH = string.Empty;
    private string _PROVIDER_IFSC_CODE = string.Empty;

    private string _PROVIDER_ACCOUNT_TYPE = string.Empty;
    private string _PROVIDER_ACCOUNT_NO = string.Empty;
    private string _PROVIDER_BEN_NAME = string.Empty;
    private int _PROVIDER_BED_STRENGTH = 0;

    private int _GENERAL_WARD_BEDS = 0;
    private int _NO_OF_BEDS_MALE = 0;
    private int _NO_OF_BEDS_FEMALE = 0;
    private int _GENERAL_WARD_THEATRES_NO = 0;

    private int  _ICU_FACILITY_NO_BEDS =0;
    private int _POST_OP_FACILITY_NO_BEDS = 0;
    private int _STEP_DOWN_FACILITY_NO_BEDS = 0;
    private string _BASIC_DIAGNOSTIC_DETAILS = string.Empty;

    private string _PATHOLOGY_BIOCHEMISTRY = string.Empty;
    private string _ECG = string.Empty;
    private string _XRAY = string.Empty;
    private string _ADVANCED_DIAG_FACILITY_AVAIL = string.Empty;

    private string _ADVANCED_DIAG_FACILITY_DETAIL = string.Empty;
    private string _ADVANCED_DIAG_FACILITY_DOC = string.Empty;
    private string _TIEDUP_FACILITY = string.Empty;
    private long _DIST_OF_TIEDUP_FACILITY = 0;

    private string _MOU_DOCUMENT = string.Empty;
    private Boolean _ROUND_CLOCK_ANES_FAC_AVAIL;
    private string _ANESTHETIST = string.Empty;
    private string _ANESTH_MOBILE = string.Empty;

    private string _ANESTH_EMAIL = string.Empty;
    private string _ANESTH_REGISTRATION_NO = string.Empty;
    private string _ANESTH_QUALIFICATION = string.Empty;
    private string _ANESTH_COLLEGE_UNIVERSITY = string.Empty;

    private int _ANESTH_YEARS_OF_EXP = 0;
    private long _OUT_PATIENTS_CASES_CURR_YEAR = 0;
    private long _OUT_PATIENTS_CASES_PREV_YEAR = 0;
    private long _OUT_PATIENTS_CASES_TWO_YEARS_PAST = 0;

    private long _IN_PATIENTS_CASES_CURR_YEAR = 0;
    private long _IN_PATIENTS_CASES_PREV_YEAR = 0;
    private long _IN_PATIENTS_CASES_TWO_YEARS_PAST = 0;
    private string _DETAILS_FACULTY_FULL_TIME = string.Empty;

    private string _FUTURE_EXPANSION_PLANS = string.Empty;
    private string _APPLICANT_DEPARTMENT = string.Empty;
    private string _APPLICANT_NAME = string.Empty;
    private string _APPLICANT_JOB_ROLE = string.Empty;

    private string _APPLICANT_EMAIL_ID = string.Empty;
    private string _APPLICANT_TELEPHONE_NO = string.Empty;
    private string _APPLICANT_FAX_NO = string.Empty;
    private string _APPLICANT_MOBILE_NO = string.Empty;

    private string _SIGNED_SEALED_APP_FORM = string.Empty;
    private string _SIGNED_SELALED_PACK_RATE_LIST = string.Empty;
    private string _SIGNED_SEALED_APP_FORM_REMARKS = string.Empty;
    private string _SIGNED_SELALED_PACK_RATE_LIST_REMARKS = string.Empty;

    private string _CREATED_BY = string.Empty;
    private string _CREATED_ON = string.Empty;
    private string _CURRENT_STATUS = string.Empty;

    private string _NABH_GOI_STANDARD = string.Empty;
    private string _NABH_GOI_STANDARD_FILE = string.Empty;
    private string _NABH_GOI_STANDARD_REMARKS = string.Empty;

    private string _HOSP_SPECIALITY = string.Empty;
    private string _HOSP_TYPE = string.Empty;
    private string _MD_DEPARTMENT = string.Empty;
    private string _MD_CEO = string.Empty;

    private string _DOCUEMNT1= string.Empty;
    private string _DOCUEMNT1_REMARKS = string.Empty;

    private string _DOCUEMNT2 = string.Empty;
    private string _DOCUEMNT2_REMARKS = string.Empty;

    private string _DOCUEMNT3 = string.Empty;
    private string _DOCUEMNT3_REMARKS = string.Empty;

    private string _DOCUEMNT4 = string.Empty;
    private string _DOCUEMNT4_REMARKS = string.Empty;

    private string _DOCUEMNT5 = string.Empty;
    private string _DOCUEMNT5_REMARKS = string.Empty;


    #endregion

    #region PROPERTIES
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public long HID
    {
        get { return _HID; }
        set { _HID = value; }
    }
    public string PROVIDER_STATUS
    {
        get { return _PROVIDER_STATUS; }
        set { _PROVIDER_STATUS = value; }
    }
    public string PROVIDER_SUBMIT_TIME
    {
        get { return _PROVIDER_SUBMIT_TIME; }
        set { _PROVIDER_SUBMIT_TIME = value; }
    }

    public string VALIDATOR_STATUS
    {
        get { return _VALIDATOR_STATUS; }
        set { _VALIDATOR_STATUS = value; }
    }
    public string VALIDATOR_REMARKS
    {
        get { return _VALIDATOR_REMARKS; }
        set { _VALIDATOR_REMARKS = value; }
    }
    public string VALIDATOR_TIME
    {
        get { return _VALIDATOR_TIME; }
        set { _VALIDATOR_TIME = value; }
    }
    public string VALIDATOR_BY
    {
        get { return _VALIDATOR_BY; }
        set { _VALIDATOR_BY = value; }
    }

    public string APPROVE_STATUS
    {
        get { return _APPROVE_STATUS; }
        set { _APPROVE_STATUS = value; }
    }
    public string APPROVE_REMARKS
    {
        get { return _APPROVE_REMARKS; }
        set { _APPROVE_REMARKS = value; }
    }
    public string APPROVE_TIME
    {
        get { return _APPROVE_TIME; }
        set { _APPROVE_TIME = value; }
    }
    public string APPROVE_BY
    {
        get { return _APPROVE_BY; }
        set { _APPROVE_BY = value; }
    }

    public string PAYER_CODE
    {
        get { return _PAYER_CODE; }
        set { _PAYER_CODE = value; }
    }
    public string PAYER_SCHEME
    {
        get { return _PAYER_SCHEME; }
        set { _PAYER_SCHEME = value; }
    }
    public string PROVIDER_ENTITY_NAME
    {
        get { return _PROVIDER_ENTITY_NAME; }
        set { _PROVIDER_ENTITY_NAME = value; }
    }
    public string PROVIDER_OWNERSHIP
    {
        get { return _PROVIDER_OWNERSHIP; }
        set { _PROVIDER_OWNERSHIP = value; }
    }

    public Boolean IS_PROVIDER_NEW
    {
        get { return _IS_PROVIDER_NEW; }
        set { _IS_PROVIDER_NEW = value; }
    }
    public string PROVIDER_TYPE
    {
        get { return _PROVIDER_TYPE; }
        set { _PROVIDER_TYPE = value; }
    }
    public string ADDRESS
    {
        get { return _ADDRESS; }
        set { _ADDRESS = value; }
    }
    public string CITY
    {
        get { return _CITY; }
        set { _CITY = value; }
    }

    public string PINCODE
    {
        get { return _PINCODE; }
        set { _PINCODE = value; }
    }
    public string DISTRICT
    {
        get { return _DISTRICT; }
        set { _DISTRICT = value; }
    }
    public string LANDMARK
    {
        get { return _LANDMARK; }
        set { _LANDMARK = value; }
    }
    public string STATE
    {
        get { return _STATE; }
        set { _STATE = value; }
    }

    public string COUNTRY
    {
        get { return _COUNTRY; }
        set { _COUNTRY = value; }
    }
    public string TELEPHONE
    {
        get { return _TELEPHONE; }
        set { _TELEPHONE = value; }
    }
    public string MOBILE
    {
        get { return _MOBILE; }
        set { _MOBILE = value; }
    }
    public string FAX
    {
        get { return _FAX; }
        set { _FAX = value; }
    }

    public string EMAIL
    {
        get { return _EMAIL; }
        set { _EMAIL = value; }
    }
    public string ALTERNATE_CONTACT_NO
    {
        get { return _ALTERNATE_CONTACT_NO; }
        set { _ALTERNATE_CONTACT_NO = value; }
    }
    public string ALTERNATE_EMAIL
    {
        get { return _ALTERNATE_EMAIL; }
        set { _ALTERNATE_EMAIL = value; }
    }
    public string ALTERNATE_COM_ADDRESS
    {
        get { return _ALTERNATE_COM_ADDRESS; }
        set { _ALTERNATE_COM_ADDRESS = value; }
    }

    public string WEB_ADDRESS 
    {
        get { return _WEB_ADDRESS; }
        set { _WEB_ADDRESS = value; }
    }
    public string MD_NAME
    {
        get { return _MD_NAME; }
        set { _MD_NAME = value; }
    }
    public string MD_MOBILE
    {
        get { return _MD_MOBILE; }
        set { _MD_MOBILE = value; }
    }
    public string MD_EMAIL
    {
        get { return _MD_EMAIL; }
        set { _MD_EMAIL = value; }
    }

    public string MD_FAX
    {
        get { return _MD_FAX; }
        set { _MD_FAX = value; }
    }
    public string REGISTRATION_NO
    {
        get { return _REGISTRATION_NO; }
        set { _REGISTRATION_NO = value; }
    }
    public string REGISTRATION_DATE
    {
        get { return _REGISTRATION_DATE; }
        set { _REGISTRATION_DATE = value; }
    }
    public string EXPIRY_DATE
    {
        get { return _EXPIRY_DATE; }
        set { _EXPIRY_DATE = value; }
    }

    public string REGISTRATION_DOC 
    {
        get { return _REGISTRATION_DOC; }
        set { _REGISTRATION_DOC = value; }
    }
    public string DECLERATION_FORM
    {
        get { return _DECLERATION_FORM; }
        set { _DECLERATION_FORM = value; }
    }
    public string HOSPITAL_PHOTO
    {
        get { return _HOSPITAL_PHOTO; }
        set { _HOSPITAL_PHOTO = value; }
    }
    public string PAN_TYPE
    {
        get { return _PAN_TYPE; }
        set { _PAN_TYPE = value; }
    }

    public string PAN_NO
    {
        get { return _PAN_NO; }
        set { _PAN_NO = value; }
    }
    public string TAN_NO
    {
        get { return _TAN_NO; }
        set { _TAN_NO = value; }
    }
    public string SERVICE_TAX_REG_NO
    {
        get { return _SERVICE_TAX_REG_NO; }
        set { _SERVICE_TAX_REG_NO = value; }
    }
    public string NAME_ON_PAN_CARD
    {
        get { return _NAME_ON_PAN_CARD; }
        set { _NAME_ON_PAN_CARD = value; }
    }

    public string FATHER_PROMOTER_NAME
    {
        get { return _FATHER_PROMOTER_NAME; }
        set { _FATHER_PROMOTER_NAME = value; }
    }
    public string DATE_OF_INCORPORATION
    {
        get { return _DATE_OF_INCORPORATION; }
        set { _DATE_OF_INCORPORATION = value; }
    }
    public string SCANNED_FILE
    {
        get { return _SCANNED_FILE; }
        set { _SCANNED_FILE = value; }
    }
    public string TAX_EXEMPT
    {
        get { return _TAX_EXEMPT; }
        set { _TAX_EXEMPT = value; }
    }

    public decimal TDS_PERCENT
    {
        get { return _TDS_PERCENT; }
        set { _TDS_PERCENT = value; }
    }
    public string EXEMPT_FROM_DATE 
    {
        get { return _EXEMPT_FROM_DATE; }
        set { _EXEMPT_FROM_DATE = value; }
    }
    public string EXEMPT_TO_DATE 
    {
        get { return _EXEMPT_TO_DATE; }
        set { _EXEMPT_TO_DATE = value; }
    }
    public string TAX_EXEMPT_REASON
    {
        get { return _TAX_EXEMPT_REASON; }
        set { _TAX_EXEMPT_REASON = value; }
    }

    public string SERVICE_TAX_REG_FROM
    {
        get { return _SERVICE_TAX_REG_FROM; }
        set { _SERVICE_TAX_REG_FROM = value; }
    }
    public string SERVICE_TAX_REG_TO
    {
        get { return _SERVICE_TAX_REG_TO; }
        set { _SERVICE_TAX_REG_TO = value; }
    }
    public string TAX_EXEMPT_CERT
    {
        get { return _TAX_EXEMPT_CERT; }
        set { _TAX_EXEMPT_CERT = value; }
    }
    public string TAN_CERTIFICATE
    {
        get { return _TAN_CERTIFICATE; }
        set { _TAN_CERTIFICATE = value; }
    }

    public string SERVICE_TAX_CERT
    {
        get { return _SERVICE_TAX_CERT; }
        set { _SERVICE_TAX_CERT = value; }
    }
    public string PROVIDER_BANK
    {
        get { return _PROVIDER_BANK; }
        set { _PROVIDER_BANK = value; }
    }
    public string PROVIDER_BANK_BRANCH
    {
        get { return _PROVIDER_BANK_BRANCH; }
        set { _PROVIDER_BANK_BRANCH = value; }
    }
    public string PROVIDER_IFSC_CODE
    {
        get { return _PROVIDER_IFSC_CODE; }
        set { _PROVIDER_IFSC_CODE = value; }
    }

    public string PROVIDER_ACCOUNT_TYPE
    {
        get { return _PROVIDER_ACCOUNT_TYPE; }
        set { _PROVIDER_ACCOUNT_TYPE = value; }
    }
    public string PROVIDER_ACCOUNT_NO
    {
        get { return _PROVIDER_ACCOUNT_NO; }
        set { _PROVIDER_ACCOUNT_NO = value; }
    }
    public string PROVIDER_BEN_NAME
    {
        get { return _PROVIDER_BEN_NAME; }
        set { _PROVIDER_BEN_NAME = value; }
    }
    public int PROVIDER_BED_STRENGTH
    {
        get { return _PROVIDER_BED_STRENGTH; }
        set { _PROVIDER_BED_STRENGTH = value; }
    }

    public int GENERAL_WARD_BEDS 
    {
        get { return _GENERAL_WARD_BEDS; }
        set { _GENERAL_WARD_BEDS = value; }
    }
    public int NO_OF_BEDS_MALE
    {
        get { return _NO_OF_BEDS_MALE; }
        set { _NO_OF_BEDS_MALE = value; }
    }
    public int NO_OF_BEDS_FEMALE
    {
        get { return _NO_OF_BEDS_FEMALE; }
        set { _NO_OF_BEDS_FEMALE = value; }
    }
    public int GENERAL_WARD_THEATRES_NO
    {
        get { return _GENERAL_WARD_THEATRES_NO; }
        set { _GENERAL_WARD_THEATRES_NO = value; }
    }

    public int ICU_FACILITY_NO_BEDS 
    {
        get { return _ICU_FACILITY_NO_BEDS; }
        set { _ICU_FACILITY_NO_BEDS = value; }
    }
    public int POST_OP_FACILITY_NO_BEDS 
    {
        get { return _POST_OP_FACILITY_NO_BEDS; }
        set { _POST_OP_FACILITY_NO_BEDS = value; }
    }
    public int STEP_DOWN_FACILITY_NO_BEDS
    {
        get { return _STEP_DOWN_FACILITY_NO_BEDS; }
        set { _STEP_DOWN_FACILITY_NO_BEDS = value; }
    }
    public string BASIC_DIAGNOSTIC_DETAILS
    {
        get { return _BASIC_DIAGNOSTIC_DETAILS; }
        set { _BASIC_DIAGNOSTIC_DETAILS = value; }
    }

    public string PATHOLOGY_BIOCHEMISTRY
    {
        get { return _PATHOLOGY_BIOCHEMISTRY; }
        set { _PATHOLOGY_BIOCHEMISTRY = value; }
    }
    public string ECG 
    {
        get { return _ECG; }
        set { _ECG = value; }
    }
    public string XRAY
    {
        get { return _XRAY; }
        set { _XRAY = value; }
    }
    public string ADVANCED_DIAG_FACILITY_AVAIL
    {
        get { return _ADVANCED_DIAG_FACILITY_AVAIL; }
        set { _ADVANCED_DIAG_FACILITY_AVAIL = value; }
    }

    public string ADVANCED_DIAG_FACILITY_DETAIL
    {
        get { return _ADVANCED_DIAG_FACILITY_DETAIL; }
        set { _ADVANCED_DIAG_FACILITY_DETAIL = value; }
    }
    public string ADVANCED_DIAG_FACILITY_DOC
    {
        get { return _ADVANCED_DIAG_FACILITY_DOC; }
        set { _ADVANCED_DIAG_FACILITY_DOC = value; }
    }
    public string TIEDUP_FACILITY
    {
        get { return _TIEDUP_FACILITY; }
        set { _TIEDUP_FACILITY = value; }
    }
    public long DIST_OF_TIEDUP_FACILITY
    {
        get { return _DIST_OF_TIEDUP_FACILITY; }
        set { _DIST_OF_TIEDUP_FACILITY = value; }
    }

    public string MOU_DOCUMENT
    {
        get { return _MOU_DOCUMENT; }
        set { _MOU_DOCUMENT = value; }
    }
    public Boolean ROUND_CLOCK_ANES_FAC_AVAIL
    {
        get { return _ROUND_CLOCK_ANES_FAC_AVAIL; }
        set { _ROUND_CLOCK_ANES_FAC_AVAIL = value; }
    }
    public string ANESTHETIST
    {
        get { return _ANESTHETIST; }
        set { _ANESTHETIST = value; }
    }
    public string ANESTH_MOBILE
    {
        get { return _ANESTH_MOBILE; }
        set { _ANESTH_MOBILE = value; }
    }

    public string ANESTH_EMAIL
    {
        get { return _ANESTH_EMAIL; }
        set { _ANESTH_EMAIL = value; }
    }
    public string ANESTH_REGISTRATION_NO
    {
        get { return _ANESTH_REGISTRATION_NO; }
        set { _ANESTH_REGISTRATION_NO = value; }
    }
    public string ANESTH_QUALIFICATION
    {
        get { return _ANESTH_QUALIFICATION; }
        set { _ANESTH_QUALIFICATION = value; }
    }
    public string ANESTH_COLLEGE_UNIVERSITY
    {
        get { return _ANESTH_COLLEGE_UNIVERSITY; }
        set { _ANESTH_COLLEGE_UNIVERSITY = value; }
    }

    public int ANESTH_YEARS_OF_EXP
    {
        get { return _ANESTH_YEARS_OF_EXP; }
        set { _ANESTH_YEARS_OF_EXP = value; }
    }
    public long OUT_PATIENTS_CASES_CURR_YEAR
    {
        get { return _OUT_PATIENTS_CASES_CURR_YEAR; }
        set { _OUT_PATIENTS_CASES_CURR_YEAR = value; }
    }
    public long OUT_PATIENTS_CASES_PREV_YEAR
    {
        get { return _OUT_PATIENTS_CASES_PREV_YEAR; }
        set { _OUT_PATIENTS_CASES_PREV_YEAR = value; }
    }
    public long OUT_PATIENTS_CASES_TWO_YEARS_PAST
    {
        get { return _OUT_PATIENTS_CASES_TWO_YEARS_PAST; }
        set { _OUT_PATIENTS_CASES_TWO_YEARS_PAST = value; }
    }

    public long IN_PATIENTS_CASES_CURR_YEAR
    {
        get { return _IN_PATIENTS_CASES_CURR_YEAR; }
        set { _IN_PATIENTS_CASES_CURR_YEAR = value; }
    }
    public long IN_PATIENTS_CASES_PREV_YEAR
    {
        get { return _IN_PATIENTS_CASES_PREV_YEAR; }
        set { _IN_PATIENTS_CASES_PREV_YEAR = value; }
    }
    public long IN_PATIENTS_CASES_TWO_YEARS_PAST
    {
        get { return _IN_PATIENTS_CASES_TWO_YEARS_PAST; }
        set { _IN_PATIENTS_CASES_TWO_YEARS_PAST = value; }
    }
    public string DETAILS_FACULTY_FULL_TIME
    {
        get { return _DETAILS_FACULTY_FULL_TIME; }
        set { _DETAILS_FACULTY_FULL_TIME = value; }
    }

    public string FUTURE_EXPANSION_PLANS
    {
        get { return _FUTURE_EXPANSION_PLANS; }
        set { _FUTURE_EXPANSION_PLANS = value; }
    }
    public string APPLICANT_DEPARTMENT
    {
        get { return _APPLICANT_DEPARTMENT; }
        set { _APPLICANT_DEPARTMENT = value; }
    }
    public string APPLICANT_NAME
    {
        get { return _APPLICANT_NAME; }
        set { _APPLICANT_NAME = value; }
    }
    public string APPLICANT_JOB_ROLE
    {
        get { return _APPLICANT_JOB_ROLE; }
        set { _APPLICANT_JOB_ROLE = value; }
    }

    public string APPLICANT_EMAIL_ID
    {
        get { return _APPLICANT_EMAIL_ID; }
        set { _APPLICANT_EMAIL_ID = value; }
    }
    public string APPLICANT_TELEPHONE_NO
    {
        get { return _APPLICANT_TELEPHONE_NO; }
        set { _APPLICANT_TELEPHONE_NO = value; }
    }
    public string APPLICANT_FAX_NO
    {
        get { return _APPLICANT_FAX_NO; }
        set { _APPLICANT_FAX_NO = value; }
    }
    public string APPLICANT_MOBILE_NO
    {
        get { return _APPLICANT_MOBILE_NO; }
        set { _APPLICANT_MOBILE_NO = value; }
    }

    public string SIGNED_SEALED_APP_FORM
    {
        get { return _SIGNED_SEALED_APP_FORM; }
        set { _SIGNED_SEALED_APP_FORM = value; }
    }
    public string SIGNED_SELALED_PACK_RATE_LIST
    {
        get { return _SIGNED_SELALED_PACK_RATE_LIST; }
        set { _SIGNED_SELALED_PACK_RATE_LIST = value; }
    }
    public string SIGNED_SEALED_APP_FORM_REMARKS
    {
        get { return _SIGNED_SEALED_APP_FORM_REMARKS; }
        set { _SIGNED_SEALED_APP_FORM_REMARKS = value; }
    }
    public string SIGNED_SELALED_PACK_RATE_LIST_REMARKS
    {
        get { return _SIGNED_SELALED_PACK_RATE_LIST_REMARKS; }
        set { _SIGNED_SELALED_PACK_RATE_LIST_REMARKS = value; }
    }


    public string CREATED_BY
    {
        get { return _CREATED_BY; }
        set { _CREATED_BY = value; }
    }
    public string CREATED_ON
    {
        get { return _CREATED_ON; }
        set { _CREATED_ON = value; }
    }
    public string CURRENT_STATUS
    {
        get { return _CURRENT_STATUS; }
        set { _CURRENT_STATUS = value; }
    }

    public string NABH_GOI_STANDARD
    {
        get { return _NABH_GOI_STANDARD; }
        set { _NABH_GOI_STANDARD = value; }
    }

    public string NABH_GOI_STANDARD_FILE
    {
        get { return _NABH_GOI_STANDARD_FILE; }
        set { _NABH_GOI_STANDARD_FILE = value; }
    }

    public string NABH_GOI_STANDARD_REMARKS
    {
        get { return _NABH_GOI_STANDARD_REMARKS; }
        set { _NABH_GOI_STANDARD_REMARKS = value; }
    }

    public string HOSP_SPECIALITY
    {
        get { return _HOSP_SPECIALITY; }
        set { _HOSP_SPECIALITY = value; }
    }

    public string HOSP_TYPE
    {
        get { return _HOSP_TYPE; }
        set { _HOSP_TYPE = value; }
    }

    public string MD_DEPARTMENT
    {
        get { return _MD_DEPARTMENT; }
        set { _MD_DEPARTMENT = value; }
    }

    public string MD_CEO
    {
        get { return _MD_CEO; }
        set { _MD_CEO = value; }
    }


    public string DOCUEMNT1
    {
        get { return _DOCUEMNT1; }
        set { _DOCUEMNT1 = value; }
    }

    public string DOCUEMNT1_REMARKS
    {
        get { return _DOCUEMNT1_REMARKS; }
        set { _DOCUEMNT1_REMARKS = value; }
    }

    public string DOCUEMNT2
    {
        get { return _DOCUEMNT2; }
        set { _DOCUEMNT2 = value; }
    }

    public string DOCUEMNT2_REMARKS
    {
        get { return _DOCUEMNT2_REMARKS; }
        set { _DOCUEMNT2_REMARKS = value; }
    }


    public string DOCUEMNT3
    {
        get { return _DOCUEMNT3; }
        set { _DOCUEMNT3 = value; }
    }

    public string DOCUEMNT3_REMARKS
    {
        get { return _DOCUEMNT3_REMARKS; }
        set { _DOCUEMNT3_REMARKS = value; }
    }

    public string DOCUEMNT4
    {
        get { return _DOCUEMNT4; }
        set { _DOCUEMNT4 = value; }
    }

    public string DOCUEMNT4_REMARKS
    {
        get { return _DOCUEMNT4_REMARKS; }
        set { _DOCUEMNT4_REMARKS = value; }
    }

    public string DOCUEMNT5
    {
        get { return _DOCUEMNT5; }
        set { _DOCUEMNT5 = value; }
    }

    public string DOCUEMNT5_REMARKS
    {
        get { return _DOCUEMNT5_REMARKS; }
        set { _DOCUEMNT5_REMARKS = value; }
    }

    #endregion
}
