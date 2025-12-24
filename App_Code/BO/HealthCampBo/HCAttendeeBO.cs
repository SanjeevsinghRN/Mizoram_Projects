using System;

/// <summary>
/// Summary description for HCAttendeeBO
/// </summary>
public class HCAttendeeBO
{
    #region CONSTRUCTOR
    public HCAttendeeBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    int _ATTENDEE_ID= 0;
    string _ENTITY_CODE = String.Empty;
	String _ATTENDEE =String.Empty;
	String _FAMILY_HEAD_NAME =String.Empty;
	String _RELATIONSHIP_WITH_MAIN_MEMB =String.Empty;
	DateTime _PATIENT_VISIT_DATE;
	String _SMART_CARD_NO =String.Empty;
	DateTime _DATE_OF_BIRTH;
	String _SEX =String.Empty;
	String _CARD_TYPE =String.Empty;
	String _CARD_NO =String.Empty;
	String _CASTE =String.Empty;
	String _OCCUPATION =String.Empty;
	String _ADDRESS =String.Empty;
	String _VILLAGE = String.Empty;
	String _TALUK = String.Empty;
	String _DISTRICT = String.Empty;
	String _CONTACT_NO = String.Empty;
    int _CHIEF_COMPLAINT_ID=0;
    int _SIGNS_AND_SYMPTOMS_ID=0;
	String _PATIENT_TYPE = String.Empty;
	String _NAME_OF_OP_PROCEDURE = String.Empty;
    String _FINAL_DIAG_ICD_CODE = String.Empty;
	int _SCREENING_DOCTOR_ID;
	String _REFERED_HOSP_CODE =String.Empty;
	String _HOSP_REF_ADDRESS =String.Empty;
	String _HOSP_REF_CONTACT_NO = String.Empty;
	DateTime _REPORTING_DATE;
	int _SPECIALITY_ID=0;
	int _SPECIALIST_ID =0;
	String _UPDATED_BY =String.Empty;
 	DateTime _UPDATE_TIME;
    #endregion

    #region PUBLIC PROPERTIES
    public int ATTENDEE_ID { get { return _ATTENDEE_ID; } set { _ATTENDEE_ID = value; } }
    public string ENTITY_CODE { get { return _ENTITY_CODE; } set { _ENTITY_CODE = value; } }
    public string ATTENDEE { get { return _ATTENDEE; } set { _ATTENDEE = value; } }
    public string FAMILY_HEAD_NAME { get { return _FAMILY_HEAD_NAME; } set { _FAMILY_HEAD_NAME = value; } }
    public string RELATIONSHIP_WITH_MAIN_MEMB { get { return _RELATIONSHIP_WITH_MAIN_MEMB; } set { _RELATIONSHIP_WITH_MAIN_MEMB = value; } }
    public DateTime PATIENT_VISIT_DATE { get { return _PATIENT_VISIT_DATE; } set { _PATIENT_VISIT_DATE = value; } }
    public string SMART_CARD_NO { get { return _SMART_CARD_NO; } set { _SMART_CARD_NO = value; } }
    public DateTime DATE_OF_BIRTH { get { return _DATE_OF_BIRTH; } set { _DATE_OF_BIRTH = value; } }
    public string SEX { get { return _SEX; } set { _SEX = value; } }
    public string CARD_TYPE { get { return _CARD_TYPE; } set { _CARD_TYPE = value; } }
    public string CARD_NO { get { return _CARD_NO; } set { _CARD_NO = value; } }
    public string CASTE { get { return _CASTE; } set { _CASTE = value; } }
    public string OCCUPATION { get { return _OCCUPATION; } set { _OCCUPATION = value; } }
    public string ADDRESS { get { return _ADDRESS; } set { _ADDRESS = value; } }
    public string VILLAGE { get { return _VILLAGE; } set { _VILLAGE = value; } }
    public string TALUK { get { return _TALUK; } set { _TALUK = value; } }
    public string DISTRICT { get { return _DISTRICT; } set { _DISTRICT = value; } }
    public string CONTACT_NO { get { return _CONTACT_NO; } set { _CONTACT_NO = value; } }
    public int CHIEF_COMPLAINT_ID { get { return _CHIEF_COMPLAINT_ID; } set { _CHIEF_COMPLAINT_ID = value; } }
    public int SIGNS_AND_SYMPTOMS_ID { get { return _SIGNS_AND_SYMPTOMS_ID; } set { _SIGNS_AND_SYMPTOMS_ID = value; } }
    public string PATIENT_TYPE { get { return _PATIENT_TYPE; } set { _PATIENT_TYPE = value; } }
    public string FINAL_DIAG_ICD_CODE { get { return _FINAL_DIAG_ICD_CODE; } set { _FINAL_DIAG_ICD_CODE = value; } }
    public string NAME_OF_OP_PROCEDURE { get { return _NAME_OF_OP_PROCEDURE; } set { _NAME_OF_OP_PROCEDURE = value; } }
    public int SCREENING_DOCTOR_ID { get { return _SCREENING_DOCTOR_ID; } set { _SCREENING_DOCTOR_ID = value; } }
    public string REFERED_HOSP_CODE { get { return _REFERED_HOSP_CODE; } set { _REFERED_HOSP_CODE = value; } }
    public string HOSP_REF_ADDRESS { get { return _HOSP_REF_ADDRESS; } set { _HOSP_REF_ADDRESS = value; } }
    public string HOSP_REF_CONTACT_NO { get { return _HOSP_REF_CONTACT_NO; } set { _HOSP_REF_CONTACT_NO = value; } }
    public DateTime REPORTING_DATE { get { return _REPORTING_DATE; } set { _REPORTING_DATE = value; } }
    public int SPECIALITY_ID { get { return _SPECIALITY_ID; } set { _SPECIALITY_ID = value; } }
    public int SPECIALIST_ID { get { return _SPECIALIST_ID; } set { _SPECIALIST_ID = value; } }
    public string UPDATED_BY { get { return _UPDATED_BY; } set { _UPDATED_BY = value; } }
    public DateTime UPDATE_TIME { get { return _UPDATE_TIME; } set { _UPDATE_TIME = value; } }
    #endregion
}
